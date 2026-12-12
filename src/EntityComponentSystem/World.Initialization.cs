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

            _ = CreateEntityFixedId(FixedIds.Components.Component);
            Archetypes.AddComponent(FixedIds.Components.Component, FixedIds.Components.Component, null);

            _ = CreateEntityFixedId(FixedIds.Components.DataComponent);
            Archetypes.AddComponent(FixedIds.Components.DataComponent, FixedIds.Components.Component, null);
            Archetypes.AddComponent(FixedIds.Components.DataComponent, FixedIds.Components.DataComponent, typeof(DataComponent));
            Archetypes.SetComponent(FixedIds.Components.DataComponent, FixedIds.Components.DataComponent, new DataComponent(typeof(DataComponent)));

            _ = CreateEntityFixedId(FixedIds.Components.Name);
            Archetypes.AddComponent(FixedIds.Components.Name, FixedIds.Components.Component, null);
            Set(FixedIds.Components.Name, FixedIds.Components.DataComponent, new DataComponent(typeof(Name)));
            Set(FixedIds.Components.Name, FixedIds.Components.Name, new Name(nameof(Name)));

            Set(FixedIds.Components.Component, FixedIds.Components.Name, new Name(nameof(Component)));
            Set(FixedIds.Components.DataComponent, FixedIds.Components.Name, new Name(nameof(DataComponent)));

            _ = CreateEntityFixedId(FixedIds.Components.RelationDefinition);
            Add(FixedIds.Components.RelationDefinition, FixedIds.Components.Component);
            Set(FixedIds.Components.RelationDefinition, FixedIds.Components.Name, new Name(nameof(RelationDefinition)));
            Set(FixedIds.Components.RelationDefinition, FixedIds.Components.DataComponent, new DataComponent(typeof(RelationDefinition)));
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
                Set(relation, FixedIds.Components.Name, new Name(Enum.GetName((BuiltInRelationType)i) ?? $"Relation #{i}"));
                Set(relation, FixedIds.Components.RelationDefinition, new RelationDefinition(i));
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
            Add(FixedIds.Relations.InstanceOf, FixedIds.Components.Unique);
            Add(FixedIds.Relations.ChildOf, FixedIds.Components.Unique);
            Add(FixedIds.Events.OnAdd, FixedIds.Components.Unique);
            Add(FixedIds.Events.OnModified, FixedIds.Components.Unique);
            Add(FixedIds.Events.OnRemove, FixedIds.Components.Unique);
            Add(FixedIds.Events.OnExtend, FixedIds.Components.Unique);
            Add(FixedIds.Events.OnKill, FixedIds.Components.Unique);
            Add(FixedIds.Events.OnTargetKill, FixedIds.Components.Unique);

            Add(FixedIds.Relations.IsA, FixedIds.Components.Transitive);

            Add(FixedIds.Relations.IsA, FixedIds.Components.Reflective);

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
            Add(FixedIds.Components.Disabled, FixedIds.Events.OnExtendIgnore);

            Add(FixedIds.Components.Singleton, FixedIds.Components.Component);
            Set(FixedIds.Components.Singleton, FixedIds.Components.Name, new Name(nameof(Singleton)));

            Add(FixedIds.Entities.World, FixedIds.Components.Singleton);
            Add(FixedIds.Entities.World, FixedIds.Entities.World);
            Set(FixedIds.Entities.World, FixedIds.Components.Name, new Name(nameof(World)));

            Add(FixedIds.Components.Prefab, FixedIds.Components.ExcludedFromQueries);
            Add(FixedIds.Components.Prefab, FixedIds.Events.OnExtendIgnore);

            Add(FixedIds.Components.Disabled, FixedIds.Components.ExcludedFromQueries);
        }

        void InitializeSystems()
        {
            Add(FixedIds.Components.SystemComponent, FixedIds.Components.Component);
            Set(FixedIds.Components.SystemComponent, FixedIds.Components.DataComponent, new DataComponent(typeof(SystemComponent)));
            Set(FixedIds.Components.SystemComponent, FixedIds.Components.Name, new Name(nameof(SystemComponent)));

            Add(FixedIds.Components.Schedule, FixedIds.Components.Component);
            Set(FixedIds.Components.Schedule, FixedIds.Components.DataComponent, new DataComponent(typeof(Schedule)));
            Set(FixedIds.Components.Schedule, FixedIds.Components.Name, new Name(nameof(Schedule)));

            Set(FixedIds.Actions.Remove, FixedIds.Components.Name, new Name("Remove Component action"));
            Set(FixedIds.Actions.Remove, FixedIds.Components.EventActionSystem, new EventActionSystem((world, eventId, entityId, componentId) =>
            {
                world.Remove(entityId, componentId);
            }));

            Set(FixedIds.Actions.Kill, FixedIds.Components.Name, new Name("Kill action"));
            Set(FixedIds.Actions.Kill, FixedIds.Components.EventActionSystem, new EventActionSystem((world, eventId, entityId, componentId) =>
            {
                world.Kill(entityId);
            }));

            Set(FixedIds.Actions.Panic, FixedIds.Components.Name, new Name("Panic action"));
            Set(FixedIds.Actions.Panic, FixedIds.Components.EventActionSystem, new EventActionSystem((world, eventId, entityId, componentId) =>
            {
                var eventEntity = new Entity(eventId, world);
                var entity = new Entity(entityId, world);
                var component = new Entity(componentId, world);

                throw new InvalidOperationException(
                    $"An invalid action ({eventEntity.DisplayName}) " +
                    $"was performed on the component {component.DisplayName}, " +
                    $"panicking due to entity {entity.DisplayName}.");
            }));

            Set(FixedIds.Components.RelationDefinition, FixedIds.Components.EventActionSystem, new EventActionSystem((world, eventId, entityId, componentId) =>
            {
                if (eventId != FixedIds.Events.OnAdd)
                {
                    return;
                }

                ref var relationDefinition = ref world.GetMutable<RelationDefinition>(entityId, FixedIds.Components.RelationDefinition);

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
            Add(FixedIds.Components.RelationDefinition, BuiltInRelationType.OnAdd.WithTarget(FixedIds.Components.RelationDefinition));
            Add(FixedIds.Components.RelationDefinition, BuiltInRelationType.OnRemove.WithTarget(FixedIds.Components.RelationDefinition));

            Set(FixedIds.Components.Singleton, FixedIds.Components.EventActionSystem, new EventActionSystem((world, eventId, entityId, componentId) =>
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
            Add(FixedIds.Components.Singleton, BuiltInRelationType.OnAdd.WithTarget(FixedIds.Components.Singleton));
            Add(FixedIds.Components.Singleton, BuiltInRelationType.OnRemove.WithTarget(FixedIds.Components.Singleton));

            Add(FixedIds.Relations.ChildOf, BuiltInRelationType.OnTargetKill.WithTarget(FixedIds.Actions.Kill));
            Add(FixedIds.Relations.IsA, BuiltInRelationType.OnTargetKill.WithTarget(FixedIds.Actions.Kill));

            Set(FixedIds.Relations.IsA, FixedIds.Components.EventActionSystem, new EventActionSystem((world, eventId, entityId, componentId) =>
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
            Add(FixedIds.Relations.IsA, BuiltInRelationType.OnAdd.WithTarget(FixedIds.Relations.IsA));
            Add(FixedIds.Relations.IsA, BuiltInRelationType.OnRemove.WithTarget(FixedIds.Relations.IsA));
        }

        void InitializeDefaultCachedQueries()
        {
            var entityFilter = new EntityFilter(this, hasDefaultExcludedComponents: false);
            entityFilter.Requires(FixedIds.Components.ExcludedFromQueries);
            var query = new Query(this, entityFilter);
            _queryParamsToQuery[typeof(ParamGroup<ExcludedFromQueries>)] = query;
            _queryParamsToQuery[typeof(With<ExcludedFromQueries>)] = query;
            _queryParamsToQuery[typeof(ExcludedFromQueries)] = query;
        }
    }
}
