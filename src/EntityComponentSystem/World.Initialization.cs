using Tourmi.EntityComponentSystem.Queries.Parameters;

namespace Tourmi.EntityComponentSystem;

public sealed partial class World // World.Initialization
{
    /// <summary>
    /// Creates and initializes the ECS world
    /// </summary>
    private World(WorldConfiguration configuration)
    {
        _entityActionsPool = new(() => new EntityActions(this));

        PreInitialize();
        InitializeRelations();
        InitializeComponents();
        ConfigureComponents();
        InitializeSystems();
        InitializeDefaultCachedQueries();

        return;

        void PreInitialize()
        {
            Ids.Reserve(FixedIds.CoreRegion);

            foreach (var region in configuration.ReservedIdentifierRegions.EmptyIfNull())
            {
                Ids.Reserve(region);
            }

            for (ushort i = 0; i < FixedIds.Relations.RegionSize; i++)
            {
                if (!Enum.IsDefined((BuiltInRelationType)i))
                {
                    continue;
                }

                _relationDefinitionIds[i] = CreateEntityFixedId(FixedIds.Relations.RegionStart + i);
            }

            var component = CreateEntityFixedId(FixedIds.Components.Component);
            Archetypes.AddComponent(component, component, null);

            var data = CreateEntityFixedId(FixedIds.Components.DataComponent);
            Archetypes.AddComponent(data, component, null);
            Archetypes.AddComponent(data, data, typeof(DataComponent));
            Archetypes.SetComponent(data, data, new DataComponent(typeof(DataComponent)));

            var name = CreateEntityFixedId(FixedIds.Components.Name);
            Archetypes.AddComponent(name, component, null);
            Set<DataComponent>(name, data, new(typeof(Name)));
            Set<Name>(name, name, new(nameof(Name)));

            Set<Name>(component, name, new(nameof(Component)));
            Set<Name>(data, name, new(nameof(DataComponent)));

            var relationDefinition = CreateEntityFixedId(FixedIds.Components.RelationDefinition);
            Add(relationDefinition, FixedIds.Components.Component);
            Set<Name>(relationDefinition, FixedIds.Components.Name, new(nameof(RelationDefinition)));
            Set<DataComponent>(relationDefinition, FixedIds.Components.DataComponent, new(typeof(RelationDefinition)));
        }

        void InitializeRelations()
        {
            for (ushort i = 0; i < FixedIds.Relations.RegionSize; i++)
            {
                if (!Enum.IsDefined((BuiltInRelationType)(i)))
                {
                    continue;
                }

                var relation = _relationDefinitionIds[i];
                Add(relation, FixedIds.Components.Component);
                Set<Name>(relation, FixedIds.Components.Name, new(Enum.GetName((BuiltInRelationType)i) ?? $"Relation #{i}"));
                Set<RelationDefinition>(relation, FixedIds.Components.RelationDefinition, new(i));
            }
        }

        void InitializeComponents()
        {
            foreach (var (type, id) in _typesToEntityIds)
            {
                if (IsAlive(id))
                {
                    continue;
                }

                _ = InitializeComponentForType(id, type);
            }
        }

        void ConfigureComponents()
        {
            this.Add<Unique>(FixedIds.Relations.InstanceOf);
            this.Add<Unique>(FixedIds.Relations.ChildOf);
            this.Add<Unique>(FixedIds.Events.OnAdd);
            this.Add<Unique>(FixedIds.Events.OnModified);
            this.Add<Unique>(FixedIds.Events.OnRemove);
            this.Add<Unique>(FixedIds.Events.OnExtend);
            this.Add<Unique>(FixedIds.Events.OnKill);
            this.Add<Unique>(FixedIds.Events.OnTargetKill);

            this.Add<Transitive>(FixedIds.Relations.IsA);

            this.Add<Reflective>(FixedIds.Relations.IsA);

            Add(FixedIds.Relations.ChildOf, FixedIds.Events.OnExtendIgnore);
            Add(FixedIds.Relations.InstanceOf, FixedIds.Events.OnExtendIgnore);
            Add(FixedIds.Relations.IsA, FixedIds.Events.OnExtendIgnore);
            Add(FixedIds.Events.OnAdd, FixedIds.Events.OnExtendIgnore);
            Add(FixedIds.Events.OnExtend, FixedIds.Events.OnExtendIgnore);
            Add(FixedIds.Events.OnKill, FixedIds.Events.OnExtendIgnore);
            Add(FixedIds.Events.OnModified, FixedIds.Events.OnExtendIgnore);
            Add(FixedIds.Events.OnRemove, FixedIds.Events.OnExtendIgnore);
            Add(FixedIds.Events.OnTargetKill, FixedIds.Events.OnExtendIgnore);
            Add(FixedIds.Components.Prefab, FixedIds.Events.OnExtendIgnore);
            Add(FixedIds.Components.Singleton, FixedIds.Events.OnExtendIgnore);
            Add(FixedIds.Components.ExcludedFromQueries, FixedIds.Events.OnExtendIgnore);

            Add(FixedIds.Components.Disabled, FixedIds.Events.OnExtendInherit);

            var singleton = new Entity(FixedIds.Components.Singleton, this);
            this.Add<Component>(singleton);
            this.Set<Name>(singleton, new(nameof(Singleton)));

            var world = new Entity(FixedIds.Entities.World, this);
            this.Add<Singleton>(world);
            this.Add(world, world);
            this.Set<Name>(world, new(nameof(World)));

            var prefab = new Entity(FixedIds.Components.Prefab, this);
            Add(prefab, FixedIds.Components.ExcludedFromQueries);
            this.Add<Relation<OnExtend, Ignore>>(prefab);

            var disabled = new Entity(FixedIds.Components.Disabled, this);
            Add(disabled, FixedIds.Components.ExcludedFromQueries);
        }

        void InitializeSystems()
        {
            var system = new Entity(FixedIds.Components.SystemComponent, this);
            this.Add<Component>(system);
            this.Set<DataComponent>(system, new(typeof(SystemComponent)));
            this.Set<Name>(system, new(nameof(SystemComponent)));

            var scheduleComponent = new Entity(FixedIds.Components.Schedule, this);
            this.Add<Component>(scheduleComponent);
            this.Set<DataComponent>(scheduleComponent, new(typeof(Schedule)));
            this.Set<Name>(scheduleComponent, new(nameof(Schedule)));

            var removeSystem = new Entity(FixedIds.Actions.Remove, this);
            this.Set<Name>(removeSystem, new("Remove Component action"));
            this.Set<EventActionSystem>(removeSystem, new((world, eventId, entityId, componentId) =>
            {
                world.Remove(entityId, componentId);
            }));

            var killSystem = new Entity(FixedIds.Actions.Kill, this);
            this.Set<Name>(killSystem, new("Kill action"));
            this.Set<EventActionSystem>(killSystem, new((world, eventId, entityId, componentId) =>
            {
                world.Kill(entityId);
            }));

            var panicSystem = new Entity(FixedIds.Actions.Panic, this);
            this.Set<Name>(panicSystem, new("Panic action"));
            this.Set<EventActionSystem>(panicSystem, new((world, eventId, entityId, componentId) =>
            {
                var eventEntity = new Entity(eventId, world);
                var entity = new Entity(entityId, world);
                var component = new Entity(componentId, world);

                throw new InvalidOperationException(
                    $"An invalid action ({eventEntity.DisplayName}) " +
                    $"was performed on the component {component.DisplayName}, " +
                    $"panicking due to entity {entity.DisplayName}.");
            }));

            var relationDefinitionComponent = new Entity(FixedIds.Components.RelationDefinition, this);
            this.Set<EventActionSystem>(relationDefinitionComponent, new((world, eventId, entityId, componentId) =>
            {
                if (eventId != FixedIds.Events.OnAdd)
                {
                    return;
                }

                ref var relationDefinition = ref world.GetMutable<RelationDefinition>(entityId);

                var relationType = relationDefinition.RelationType;
                while (relationType == 0)
                {
                    if (_currentRelationId == 0)
                    {
                        throw new InvalidOperationException("Cannot create new relation type, ran out of ids");
                    }

                    if (_relationDefinitionIds[_currentRelationId] == default)
                    {
                        relationType = _currentRelationId;
                    }

                    _currentRelationId++;
                }

                relationDefinition = new(relationType);
                _relationDefinitionIds[relationDefinition.RelationType] = entityId;
            }));
            relationDefinitionComponent.AddRelation(BuiltInRelationType.OnAdd, relationDefinitionComponent);
            relationDefinitionComponent.AddRelation(BuiltInRelationType.OnRemove, relationDefinitionComponent);

            var singletonComponent = new Entity(FixedIds.Components.Singleton, this);
            this.Set<EventActionSystem>(singletonComponent, new((world, eventId, entityId, componentId) =>
            {
                var entity = new Entity(entityId, world);
                if (eventId == FixedIds.Events.OnAdd)
                {
                    entity.Add(entity);
                }
                else if (eventId == FixedIds.Events.OnRemove)
                {
                    entity.Remove(entity);
                }
            }));
            singletonComponent.AddRelation(BuiltInRelationType.OnAdd, singletonComponent);
            singletonComponent.AddRelation(BuiltInRelationType.OnRemove, singletonComponent);

            this.Add<Relation<OnTargetKill, Kill>>(FixedIds.Relations.ChildOf);
            this.Add<Relation<OnTargetKill, Kill>>(FixedIds.Relations.IsA);

            var isAComponent = new Entity(FixedIds.Relations.IsA, this);
            this.Set<EventActionSystem>(isAComponent, new((world, eventId, entityId, componentId) =>
            {
                if (eventId == FixedIds.Events.OnAdd && componentId.IsRelationId)
                {
                    var superEntityId = Ids.GetCurrentId(componentId.ShortId);
                    var superArchetype = Archetypes.GetEntityArchetype(superEntityId);
                    if (superArchetype is null)
                    {
                        return;
                    }

                    for (var i = 0; i < superArchetype.Components.Length; i++)
                    {
                        var superComponentId = superArchetype.Components[i];
                        var superComponentDefinition = GetComponentDefinition(superComponentId);
                        if (superComponentDefinition.Has(FixedIds.Events.OnExtendIgnore) || superComponentDefinition.Has(FixedIds.Events.OnExtendInherit))
                        {
                            continue;
                        }

                        CopyValueFrom(entityId, superEntityId, superComponentId);
                    }

                    // unsure if we need to notify queries here
                }
                else if (eventId == FixedIds.Events.OnRemove)
                {
                    // unsure if we need to notify queries here
                }
            }));
            isAComponent.AddRelation(BuiltInRelationType.OnAdd, isAComponent);
            isAComponent.AddRelation(BuiltInRelationType.OnRemove, isAComponent);
        }

        void InitializeDefaultCachedQueries()
        {
            var entityFilter = new EntityFilter(this, shouldFetchDefaultExcludedComponents: false);
            entityFilter.Requires(FixedIds.Components.ExcludedFromQueries);
            var query = new Query(this, entityFilter);
            _queryParamsToQuery[typeof(ParamGroup<ExcludedFromQueries>)] = query;
            _queryParamsToQuery[typeof(With<ExcludedFromQueries>)] = query;
            _queryParamsToQuery[typeof(ExcludedFromQueries)] = query;
        }
    }
}
