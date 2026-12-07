using Tourmi.EntityComponentSystem.Components.Tags;

namespace Tourmi.EntityComponentSystem;

[TestFixture]
internal class GeneralTests
{
    private record struct Position(int X, int Y);
    private record struct Speed(int X, int Y);
    private record struct SomeComponent(float SomeValue);

    [ComponentRelationType(RelationId)]
    [TagComponent]
    private record struct SomeCustomRelation()
    {
        internal const ushort RelationId = 256;
    }

    [ComponentRelationType(RelationId)]
    private readonly record struct Requires(
        Requires.DependencyMissingBehavior MissingBehavior = default,
        Requires.DependencyRemovedBehavior RemovedBehavior = default)
    {
        internal const ushort RelationId = 257;

        internal enum DependencyMissingBehavior
        {
            Add = 0,
            Cancel = 1,
            Panic = 2,
        }

        internal enum DependencyRemovedBehavior
        {
            RemoveThis = 0,
            Cancel = 1,
            Panic = 2,
        }
    }

    [Test]
    public void CreateKillAndIdRecycling()
    {
        var ecs = World.Create();

        var someEntity = ecs.CreateEntity();
        Assert.That(someEntity.IsAlive);

        someEntity.Kill();
        Assert.That(someEntity.IsAlive, Is.False);

        var newEntity = ecs.CreateEntity();
        Assert.That(newEntity.Id.ShortId, Is.EqualTo(someEntity.Id.ShortId));
        Assert.That(newEntity.Id.Version, Is.EqualTo(1));

        var secondEntity = ecs.CreateEntity();
        Assert.That(secondEntity.Id.ShortId, Is.EqualTo(newEntity.Id.ShortId + 1));
    }

    [Test]
    public void KillComponent()
    {
        var ecs = World.Create();

        var someEntity1 = ecs.CreateEntity();
        var someEntity2 = ecs.CreateEntity();
        var someEntity3 = ecs.CreateEntity();

        someEntity1.Add(someEntity2);
        someEntity1.AddRelation(BuiltInRelationType.SubscribedTo, someEntity3);

        Assert.That(someEntity1.Has(someEntity2));
        Assert.That(someEntity1.HasRelation(BuiltInRelationType.SubscribedTo, someEntity3));

        someEntity2.Kill();
        someEntity3.Kill();

        Assert.That(someEntity1.IsAlive);
        Assert.That(someEntity1.Has(someEntity2), Is.False);
        Assert.That(someEntity1.HasRelation(BuiltInRelationType.SubscribedTo, someEntity3), Is.False);
    }

    [Test]
    public void GetSetAndAddComponent()
    {
        var ecs = World.Create();

        var entity = ecs.CreateEntity();
        entity.Set(new Name() { Value = "SomeName" });
        Assert.That(entity.Get<Name>().Value, Is.EqualTo("SomeName"));

        entity.Set(4);

        Assert.That(entity.Get<int>(), Is.EqualTo(4));
        Assert.That(entity.Get<Name>().Value, Is.EqualTo("SomeName"));

        entity.Remove<Name>();
        Assert.That(entity.Get<Name>(), Is.Default);
        Assert.That(entity.Get<int>(), Is.EqualTo(4));
    }

    [Test]
    public void Refs()
    {
        var ecs = World.Create();

        var entity = ecs.CreateEntity();
        entity.Set<Name>(new("SomeName"));
        ref var nameRef = ref entity.GetMutable<Name>();
        nameRef = new Name("NewName");

        Assert.That(entity.Get<Name>().Value, Is.EqualTo("NewName"));

        entity.Set<Position>(new(1, 2));
        ref var position = ref entity.GetMutable<Position>();
        position.X = 5;
        position.Y = 6;

        Assert.That(entity.Get<Position>(), Is.EqualTo(new Position(5, 6)));
    }

    [Test]
    public void Relations()
    {
        var ecs = World.Create();

        var parent = ecs.CreateEntity();
        var child = ecs.CreateEntity();
        var relationId = new RelationComponentIdentifier(parent.Id.ShortId, BuiltInRelationType.ChildOf);
        child.ChildOf(parent);

        Assert.That(child.Has(relationId));

        var dependency1 = ecs.CreateEntity();
        var dependency2 = ecs.CreateEntity();
        var dependent = ecs.CreateEntity();

        dependent.Set(
            new RelationComponentIdentifier(dependency1.Id.ShortId, Requires.RelationId),
            new Requires(Requires.DependencyMissingBehavior.Add, Requires.DependencyRemovedBehavior.RemoveThis));
        dependent.Set(
            new RelationComponentIdentifier(dependency2.Id.ShortId, Requires.RelationId),
            new Requires(Requires.DependencyMissingBehavior.Panic, Requires.DependencyRemovedBehavior.Panic));

        var relationValue1 = dependent.Get<Requires>(new RelationComponentIdentifier(dependency1.Id.ShortId, Requires.RelationId));
        var relationValue2 = dependent.Get<Requires>(new RelationComponentIdentifier(dependency2.Id.ShortId, Requires.RelationId));

        Assert.Multiple(() =>
        {
            Assert.That(relationValue1,
                Is.EqualTo(new Requires(Requires.DependencyMissingBehavior.Add, Requires.DependencyRemovedBehavior.RemoveThis)));
            Assert.That(relationValue2,
                Is.EqualTo(new Requires(Requires.DependencyMissingBehavior.Panic, Requires.DependencyRemovedBehavior.Panic)));
        });
    }

    [Test]
    public void StronglyTypedRelations()
    {
        var ecs = World.Create();

        var entity = ecs.CreateEntity();
        entity.DependsOn<Position>();

        var expectedId = new RelationComponentIdentifier(ecs.GetEntityForType<Position>().Id.ShortId, BuiltInRelationType.DependsOn);

        Assert.That(ecs.GetEntityForType<Relation<DependsOn, Position>>().Id.Value, Is.EqualTo(expectedId.Value));
    }

    [Test]
    public void QueryArchetypeCaching()
    {
        var ecs = World.Create();

        var entity = ecs.CreateEntity();
        entity.Add<Name>();
        ref var name = ref entity.GetMutable<Name>();
        name = new("SomeName");

        using var query = Query.FromQueryParam<ParamGroup<Name, Position>>(ecs);

        Assert.That(query.GetEntityIds(), Has.None.EqualTo(entity.Id));

        entity.Add<Position>();
        ref var position = ref entity.GetMutable<Position>();
        position = new Position(1, 2);

        Assert.That(query.GetEntityIds(), Has.One.EqualTo(entity.Id));

        entity.Remove<Name>();

        Assert.That(query.GetEntityIds(), Has.None.EqualTo(entity.Id));
    }

    [Test]
    public void QueryWithWithout()
    {
        var ecs = World.Create();

        using var query = Query.FromQueryParam<ParamGroup<With<Name>, Without<Position>>>(ecs);

        var entity1 = ecs.CreateEntity();
        var entity2 = ecs.CreateEntity();
        entity2.Set<Name>(new("SomeName2"));
        var entity3 = ecs.CreateEntity();
        entity3.Set<Name>(new("SomeName3"));
        entity3.Set<Position>(new(1, 2));

        var entityIds = query.GetEntityIds().ToArray();

        Assert.That(entityIds, Has.None.EqualTo(entity1.Id));
        Assert.That(entityIds, Has.One.EqualTo(entity2.Id));
        Assert.That(entityIds, Has.None.EqualTo(entity3.Id));
    }

    [Test]
    public void EmptyQuery()
    {
        var ecs = World.Create();

        using var query = Query.FromDynamicParam<Identifier>(ecs);

        var entity1 = ecs.CreateEntity();
        var entity2 = ecs.CreateEntity();
        entity2.Set<Name>(new("SomeName2"));
        var entity3 = ecs.CreateEntity();
        entity3.Set<Name>(new("SomeName3"));
        entity3.Set<Position>(new(1, 2));

        var entityIds = query.GetEntityIds().ToArray();

        Assert.That(entityIds, Has.One.EqualTo(entity1.Id));
        Assert.That(entityIds, Has.One.EqualTo(entity2.Id));
        Assert.That(entityIds, Has.One.EqualTo(entity3.Id));
    }

    [Test]
    public void QueryForeach()
    {
        var ecs = World.Create();

        var entity1 = ecs.CreateEntity();
        entity1.Set<Name>(new("SomeName1"));
        entity1.Set<Position>(new(1, 1));
        entity1.Set<Speed>(new(10, 20));

        var entity2 = ecs.CreateEntity();
        entity2.Set<Name>(new("SomeName2"));
        entity2.Set<Position>(new(2, 2));
        entity2.Set<Speed>(new(10, 20));

        var entity3 = ecs.CreateEntity();
        entity3.Set<Name>(new("WrongName"));
        entity3.Set<Position>(new(3, 3));
        entity3.Set<Speed>(new(10, 20));

        var entity4 = ecs.CreateEntity();
        entity4.Set<Name>(new("SomeName4"));
        entity4.Set<Position>(new(4, 4));

        using var query = Query.FromQueryParam<ParamGroup<Identifier, RefReadonly<Name>, Ref<Position>, Optional<Speed>>>(ecs);

        Assert.That(entity1.Get<Position>(), Is.EqualTo(new Position(1, 1)));
        Assert.That(entity2.Get<Position>(), Is.EqualTo(new Position(2, 2)));
        Assert.That(entity3.Get<Position>(), Is.EqualTo(new Position(3, 3)));
        Assert.That(entity4.Get<Position>(), Is.EqualTo(new Position(4, 4)));

        query.ForEach((ParamGroup<Identifier, RefReadonly<Name>, Ref<Position>, Optional<Speed>> param) =>
        {
            (var id, var name, var position, var speed) = param;
            if (!name.Reference.Value.Contains("SomeName", StringComparison.InvariantCultureIgnoreCase))
            {
                position.Reference = new(-10, -20);
                return;
            }

            position.Reference.X += speed.ValueOrDefault.X;
            position.Reference.Y += speed.ValueOrDefault.Y;
            return;
        });

        Assert.That(entity1.Get<Position>(), Is.EqualTo(new Position(11, 21)));
        Assert.That(entity2.Get<Position>(), Is.EqualTo(new Position(12, 22)));
        Assert.That(entity3.Get<Position>(), Is.EqualTo(new Position(-10, -20)));
        Assert.That(entity4.Get<Position>(), Is.EqualTo(new Position(4, 4)));
    }

    [Test]
    public void QueryEntities()
    {
        var ecs = World.Create();

        using var query = Query.FromQueryParam<ParamGroup<Entity, Include<Prefab>>>(ecs);

        var entity = ecs.CreateEntity();
        var component = ecs.CreateTag();
        var prefab = ecs.CreatePrefab();

        var entityIds = query.GetEntityIds().ToArray();

        Assert.That(entityIds, Has.One.EqualTo(entity.Id));
        Assert.That(entityIds, Has.One.EqualTo(component.Id));
        Assert.That(entityIds, Has.One.EqualTo(prefab.Id));
    }

    [Test]
    public void QueryComponents()
    {
        var ecs = World.Create();

        using var query = Query.FromDynamicParam<ComponentEntity>(ecs);

        var entity = ecs.CreateEntity();
        var component = ecs.CreateTag();
        var prefab = ecs.CreatePrefab();

        var entityIds = query.GetEntityIds().ToArray();

        Assert.That(entityIds, Has.None.EqualTo(entity.Id));
        Assert.That(entityIds, Has.One.EqualTo(component.Id));
        Assert.That(entityIds, Has.None.EqualTo(prefab.Id));
    }

    [Test]
    public void QueryPrefabs()
    {
        var ecs = World.Create();

        using var query = Query.FromDynamicParam<PrefabEntity>(ecs);

        var entity = ecs.CreateEntity();
        var component = ecs.CreateTag();
        var prefab = ecs.CreatePrefab();

        var entityIds = query.GetEntityIds().ToArray();

        Assert.That(entityIds, Has.None.EqualTo(entity.Id));
        Assert.That(entityIds, Has.None.EqualTo(component.Id));
        Assert.That(entityIds, Has.One.EqualTo(prefab.Id));
    }

    [Test]
    public void Systems()
    {
        var ecs = World.Create();
        _ = ecs.AddSystem((Identifier id, RefReadonly<Name> name, Ref<Position> position, Ref<Speed> speedRef) =>
        {
            ref var speed = ref speedRef.Reference;
            speed.X *= 2;
            speed.Y *= 2;
        });
        _ = ecs.AddSystem((Identifier id, Name name, Speed speed, Ref<Position> positionRef) =>
        {
            ref var position = ref positionRef.Reference;
            position.X += speed.X;
            position.Y += speed.Y;
        });
        _ = ecs.AddSystem((Identifier id, Name name, Ref<Position> positionRef) =>
        {
            ref var position = ref positionRef.Reference;
            if (name.Value == "WrongName")
            {
                position = new(50, 50);
            }
        });

        var someEntity1 = ecs.CreateEntity();
        someEntity1.Set<Name>(new("SomeName1"));
        someEntity1.Set<Position>(new(1, 1));
        someEntity1.Set<Speed>(new(1, 1));

        var someEntity2 = ecs.CreateEntity();
        someEntity2.Set<Name>(new("SomeName2"));
        someEntity2.Set<Position>(new(2, 2));
        someEntity2.Set<Speed>(new(2, 2));

        var someEntity3 = ecs.CreateEntity();
        someEntity3.Set<Name>(new("WrongName"));
        someEntity3.Set<Position>(new(3, 3));
        someEntity3.Set<Speed>(new(3, 3));

        ecs.Tick();

        Assert.That(someEntity1.Get<Position>(), Is.EqualTo(new Position(3, 3)));
        Assert.That(someEntity2.Get<Position>(), Is.EqualTo(new Position(6, 6)));
        Assert.That(someEntity3.Get<Position>(), Is.EqualTo(new Position(50, 50)));

        ecs.Tick();

        Assert.That(someEntity1.Get<Position>(), Is.EqualTo(new Position(7, 7)));
        Assert.That(someEntity2.Get<Position>(), Is.EqualTo(new Position(14, 14)));
        Assert.That(someEntity3.Get<Position>(), Is.EqualTo(new Position(50, 50)));
    }

    [Test]
    public void QueuedActions()
    {
        var ecs = World.Create();

        var entityQuery = Query.FromQueryParam<ParamGroup<Name, Position, Speed, int>>(ecs);

        _ = ecs.AddSystem((Identifier id, Name name, Position position, Speed speed, int i, EntityActions actions) =>
        {
            var entity = actions.CreateEntity($"Child of {name}");
            entity.Set(i);
            entity.Add<Position>();
            Assert.That(entity.Has<Position>(), Is.True);

            entity.Set(position);
            Assert.That(entity.Get<Position>(), Is.EqualTo(position));

            ref var mutablePosition = ref entity.GetMutable<Position>();
            mutablePosition.X += speed.X;
            mutablePosition.Y += speed.Y;

            Assert.That(entity.Get<Position>(), Is.EqualTo(mutablePosition));

            entity.Set(speed);
            Assert.That(entity.Has<Speed>(), Is.True);

            actions.Kill(id);
            Assert.That(actions.IsAlive(id), Is.False);
        });

        var someEntity1 = ecs.CreateEntity();
        someEntity1.Set<Name>(new("SomeName1"));
        someEntity1.Set<Position>(new(1, 1));
        someEntity1.Set<Speed>(new(1, 1));
        someEntity1.Set<int>(1);

        var someEntity2 = ecs.CreateEntity();
        someEntity2.Set<Name>(new("SomeName2"));
        someEntity2.Set<Position>(new(2, 2));
        someEntity2.Set<Speed>(new(2, 2));
        someEntity2.Set<int>(2);

        var someEntity3 = ecs.CreateEntity();
        someEntity3.Set<Name>(new("SomeName3"));
        someEntity3.Set<Position>(new(3, 3));
        someEntity3.Set<Speed>(new(3, 3));
        someEntity3.Set<int>(3);

        ecs.Tick();

        Assert.That(someEntity1.IsAlive, Is.False);
        Assert.That(someEntity2.IsAlive, Is.False);
        Assert.That(someEntity3.IsAlive, Is.False);

        var childEntityEntries = entityQuery.GetEntityEntries().ToArray();
        Assert.That(childEntityEntries, Has.Length.EqualTo(3));

        foreach (var entry in childEntityEntries)
        {
            Assert.Multiple(() =>
            {
                var entity = new Entity(entry.Archetype.Entities[entry.Index], ecs);
                var i = entity.Get<int>();

                Assert.That(entity.Get<Name>().Value, Is.EqualTo($"Child of SomeName{i}"));
                Assert.That(entity.Get<Position>(), Is.EqualTo(new Position(i + i, i + i)));
                Assert.That(entity.Get<Speed>(), Is.EqualTo(new Speed(i, i)));
            });
        }

        entityQuery.ForEach((Entity entity) => entity.Kill());

        ecs.RunQueuedActions();

        var queryRemainingEntities = entityQuery.GetEntityEntries().ToArray();
        Assert.That(queryRemainingEntities, Is.Empty);
    }

    [Test]
    public void QueryWildcardTarget()
    {
        var ecs = World.Create();

        var someEntity1 = ecs.CreateEntity();
        someEntity1.Set<Name>(new("SomeName1"));

        var someEntity2 = ecs.CreateEntity();
        someEntity2.Set<Name>(new("SomeName2"));
        someEntity2.AddRelation(BuiltInRelationType.ChildOf, someEntity1);

        var someEntity3 = ecs.CreateEntity();
        someEntity3.Set<Name>(new("SomeName3"));
        someEntity3.AddRelation(BuiltInRelationType.DependsOn, someEntity1);

        var someEntity4 = ecs.CreateEntity();
        someEntity4.Set<Name>(new("SomeName4"));
        someEntity4.AddRelation(BuiltInRelationType.ChildOf, someEntity2);

        using var query = Query.FromQueryParam<ParamGroup<Relation<ChildOf, Wildcard>, Without<Relation<ChildOf, Parameter1>>>>(ecs, someEntity2);
        var entities = query.GetEntityIds().ToArray();

        Assert.That(entities, Does.Not.Contain(someEntity1.Id));
        Assert.That(entities, Contains.Item(someEntity2.Id));
        Assert.That(entities, Does.Not.Contain(someEntity3.Id));
        Assert.That(entities, Does.Not.Contain(someEntity4.Id));
    }

    [Test]
    public void QueryWildcardRelationType()
    {
        var ecs = World.Create();

        var someEntity1 = ecs.CreateEntity();
        someEntity1.Set<Name>(new("SomeName1"));

        var someEntity2 = ecs.CreateEntity();
        someEntity2.Set<Name>(new("SomeName2"));
        someEntity2.AddRelation(BuiltInRelationType.ChildOf, someEntity1);

        var someEntity3 = ecs.CreateEntity();
        someEntity3.Set<Name>(new("SomeName3"));
        someEntity3.AddRelation(BuiltInRelationType.DependsOn, someEntity1);

        var someEntity4 = ecs.CreateEntity();
        someEntity4.Set<Name>(new("SomeName4"));
        someEntity4.AddRelation(BuiltInRelationType.ChildOf, someEntity2);

        using var query = Query.FromQueryParam<ParamGroup<Relation<Wildcard, Parameter1>, Without<Relation<DependsOn, Wildcard>>>>(ecs, someEntity1);
        var entities = query.GetEntityIds().ToArray();

        Assert.That(entities, Does.Not.Contain(someEntity1.Id));
        Assert.That(entities, Contains.Item(someEntity2.Id));
        Assert.That(entities, Does.Not.Contain(someEntity3.Id));
        Assert.That(entities, Does.Not.Contain(someEntity4.Id));
    }

    [Test]
    public void QueryWildcardWildcard()
    {
        var ecs = World.Create();

        var someEntity1 = ecs.CreateEntity();
        someEntity1.Set<Name>(new("SomeName1"));

        var someEntity2 = ecs.CreateEntity();
        someEntity2.Set<Name>(new("SomeName2"));
        someEntity2.AddRelation(BuiltInRelationType.ChildOf, someEntity1);

        var someEntity3 = ecs.CreateEntity();
        someEntity3.Set<Name>(new("SomeName3"));
        someEntity3.AddRelation(BuiltInRelationType.DependsOn, someEntity1);

        var someEntity4 = ecs.CreateEntity();
        someEntity4.Set<Name>(new("SomeName4"));
        someEntity4.AddRelation(BuiltInRelationType.ChildOf, someEntity2);

        using var query = Query.FromQueryParam<ParamGroup<Relation<Wildcard, Wildcard>, Without<Relation<DependsOn, Wildcard>>, Without<Relation<Wildcard, Parameter1>>>>(ecs, someEntity2);
        var entities = query.GetEntityIds().ToArray();

        Assert.That(entities, Does.Not.Contain(someEntity1.Id));
        Assert.That(entities, Contains.Item(someEntity2.Id));
        Assert.That(entities, Does.Not.Contain(someEntity3.Id));
        Assert.That(entities, Does.Not.Contain(someEntity4.Id));
    }

    [Test]
    public void SystemWildcardWildcard()
    {
        var ecs = World.Create();

        var someEntity1 = ecs.CreateEntity();
        someEntity1.Set<Name>(new("SomeName1"));
        someEntity1.Set<Position>(new(1, 1));

        var someEntity2 = ecs.CreateEntity();
        someEntity2.Set<Name>(new("SomeName2"));
        someEntity2.Set<Position>(new(1, 1));
        someEntity2.AddRelation(BuiltInRelationType.ChildOf, someEntity1);

        var someEntity3 = ecs.CreateEntity();
        someEntity3.Set<Name>(new("SomeName3"));
        someEntity3.Set<Position>(new(1, 1));
        someEntity3.AddRelation(BuiltInRelationType.DependsOn, someEntity1);

        var someEntity4 = ecs.CreateEntity();
        someEntity4.Set<Name>(new("SomeName4"));
        someEntity4.Set<Position>(new(1, 1));
        someEntity4.AddRelation<ChildOf, Speed>();

        _ = ecs.AddSystem((ParamGroup<Ref<Position>, With<Relation<Wildcard, Wildcard>>, Without<Relation<DependsOn, Wildcard>>, Without<Relation<Wildcard, Speed>>> p) =>
        {
            p.Value1.Reference = new Position(2, 2);
        });

        ecs.Tick();

        Assert.That(someEntity1.Get<Position>(), Is.EqualTo(new Position(1, 1)));
        Assert.That(someEntity2.Get<Position>(), Is.EqualTo(new Position(2, 2)));
        Assert.That(someEntity3.Get<Position>(), Is.EqualTo(new Position(1, 1)));
        Assert.That(someEntity4.Get<Position>(), Is.EqualTo(new Position(1, 1)));
    }

    [Test]
    public void HasWildcardComponent()
    {
        var ecs = World.Create();

        var someEntity1 = ecs.CreateEntity();
        someEntity1.ChildOf<Speed>();

        Assert.That(someEntity1.HasRelation<ChildOf, Speed>());
        Assert.That(someEntity1.HasRelation<ChildOf, Wildcard>());
        Assert.That(someEntity1.HasRelation<Wildcard, Speed>());
        Assert.That(someEntity1.HasRelation<Wildcard, Wildcard>());
    }

    [Test]
    public void CannotAddWildcardRelation()
    {
        var ecs = World.Create();

        var someEntity1 = ecs.CreateEntity();
        someEntity1.ChildOf<Wildcard>();
        someEntity1.AddRelation<Wildcard, Speed>();

        Assert.That(someEntity1.HasRelation<ChildOf, Wildcard>(), Is.False);
        Assert.That(someEntity1.HasRelation<Wildcard, Speed>(), Is.False);
    }

    [Test]
    public void ChildOfKill()
    {
        var ecs = World.Create();

        var child = ecs.CreateEntity();
        var parent = ecs.CreateEntity();
        child.ChildOf(parent);

        var grandParent = ecs.CreateEntity();
        parent.ChildOf(grandParent);

        Assert.That(grandParent.IsAlive);
        Assert.That(parent.IsAlive);
        Assert.That(child.IsAlive);

        grandParent.Kill();

        Assert.That(grandParent.IsAlive, Is.False);
        Assert.That(parent.IsAlive, Is.False);
        Assert.That(child.IsAlive, Is.False);
    }

    [Test]
    public void PanicOnKill()
    {
        var ecs = World.Create();

        var child = ecs.CreateEntity();
        var component = ecs.CreateEntity();
        component.AddRelation<OnKill, Panic>();
        child.Add(component);

        var componentId = component.Id;

        Assert.That(() => ecs.Kill(componentId), Throws.Exception);
    }

    [Test]
    public void PanicOnTargetKill()
    {
        var ecs = World.Create();

        var child = ecs.CreateEntity();
        var target = ecs.CreateEntity();
        var relationDefinition = ecs.GetEntityForType<SomeCustomRelation>();
        relationDefinition.AddRelation<OnTargetKill, Panic>();
        child.AddRelation(SomeCustomRelation.RelationId, target);

        var targetId = target.Id;

        Assert.That(() => ecs.Kill(targetId), Throws.Exception);
    }

    [Test]
    public void UniqueMetaComponent()
    {
        var ecs = World.Create();

        var child = ecs.CreateEntity();
        var oldParent = ecs.CreateEntity();
        child.ChildOf(oldParent);

        Assert.That(child.HasRelation(BuiltInRelationType.ChildOf, oldParent));

        var newParent = ecs.CreateEntity();
        child.ChildOf(newParent);

        Assert.That(child.HasRelation(BuiltInRelationType.ChildOf, newParent));
        Assert.That(child.HasRelation(BuiltInRelationType.ChildOf, oldParent), Is.False);
    }

    [Test]
    public void OnAddModifiedRemoveEvents()
    {
        var ecs = World.Create();

        var hasOnAddHandlerRun = false;
        var hasOnModifiedHandlerRun = false;
        var hasOnRemoveHandlerRun = false;

        var component = ecs.CreateComponent<float>();
        _ = component.OnAdd((world, eventId, entityId, componentId) =>
            {
                hasOnAddHandlerRun = true;
            }).OnModified((world, eventId, entityId, componentId) =>
            {
                hasOnModifiedHandlerRun = true;
            }).OnRemove((world, eventId, entityId, componentId) =>
            {
                hasOnRemoveHandlerRun = true;
            });

        var entity = ecs.CreateEntity();

        entity.Add(component);
        Assert.That(hasOnAddHandlerRun, Is.True);
        Assert.That(hasOnModifiedHandlerRun, Is.False);
        Assert.That(hasOnRemoveHandlerRun, Is.False);

        hasOnAddHandlerRun = false;
        entity.Set(component, 1f);
        Assert.That(hasOnAddHandlerRun, Is.False);
        Assert.That(hasOnModifiedHandlerRun, Is.True);
        Assert.That(hasOnRemoveHandlerRun, Is.False);

        hasOnModifiedHandlerRun = false;
        entity.Modified(component);
        Assert.That(hasOnAddHandlerRun, Is.False);
        Assert.That(hasOnModifiedHandlerRun, Is.True);
        Assert.That(hasOnRemoveHandlerRun, Is.False);

        hasOnModifiedHandlerRun = false;
        entity.Remove(component);
        Assert.That(hasOnAddHandlerRun, Is.False);
        Assert.That(hasOnModifiedHandlerRun, Is.False);
        Assert.That(hasOnRemoveHandlerRun, Is.True);
    }

    [Test]
    public void OnAddModifiedRemoveRelationEvents()
    {
        var ecs = World.Create();

        var hasOnAddHandlerRun = false;
        var hasOnModifiedHandlerRun = false;
        var hasOnRemoveHandlerRun = false;

        var relationDefinition = new ComponentEntity(ecs.GetEntityForType<Requires>());
        _ = relationDefinition.OnAdd((world, eventId, entityId, componentId) =>
        {
            hasOnAddHandlerRun = true;
        }).OnModified((world, eventId, entityId, componentId) =>
        {
            hasOnModifiedHandlerRun = true;
        }).OnRemove((world, eventId, entityId, componentId) =>
        {
            hasOnRemoveHandlerRun = true;
        });

        var entity = ecs.CreateEntity();
        var targetEntity = ecs.CreateEntity();
        var relationId = new RelationComponentIdentifier(targetEntity.Id.ShortId, Requires.RelationId);

        entity.AddRelation(257, targetEntity);
        Assert.That(hasOnAddHandlerRun, Is.True);
        Assert.That(hasOnModifiedHandlerRun, Is.False);
        Assert.That(hasOnRemoveHandlerRun, Is.False);

        hasOnAddHandlerRun = false;
        entity.Set(relationId, new Requires());
        Assert.That(hasOnAddHandlerRun, Is.False);
        Assert.That(hasOnModifiedHandlerRun, Is.True);
        Assert.That(hasOnRemoveHandlerRun, Is.False);

        hasOnModifiedHandlerRun = false;
        entity.Modified(relationId);
        Assert.That(hasOnAddHandlerRun, Is.False);
        Assert.That(hasOnModifiedHandlerRun, Is.True);
        Assert.That(hasOnRemoveHandlerRun, Is.False);

        hasOnModifiedHandlerRun = false;
        entity.RemoveRelation(257, targetEntity);
        Assert.That(hasOnAddHandlerRun, Is.False);
        Assert.That(hasOnModifiedHandlerRun, Is.False);
        Assert.That(hasOnRemoveHandlerRun, Is.True);
    }

    [Test]
    public void Singleton()
    {
        var ecs = World.Create();

        var singletonEntity = ecs.CreateEntity();
        singletonEntity.Add<Singleton>();

        Assert.That(singletonEntity.Has(singletonEntity));

        singletonEntity.Remove<Singleton>();
        Assert.That(singletonEntity.Has(singletonEntity), Is.False);
    }

    [Test]
    public void Symmetric()
    {
        var ecs = World.Create();

        var component = ecs.CreateEntity();
        component.Add<RelationDefinition>();
        var isDating = component.Get<RelationDefinition>().RelationType;
        component.Add<Symmetric>();

        var entity1 = ecs.CreateEntity();
        var entity2 = ecs.CreateEntity();

        entity1.AddRelation(isDating, entity2);

        Assert.That(entity1.HasRelation(isDating, entity2));
        Assert.That(entity2.HasRelation(isDating, entity1));

        entity2.RemoveRelation(isDating, entity1);

        Assert.That(entity1.HasRelation(isDating, entity2), Is.False);
        Assert.That(entity2.HasRelation(isDating, entity1), Is.False);
    }

    [Test]
    public void Reflective()
    {
        var ecs = World.Create();

        var component = ecs.CreateEntity();
        component.Add<RelationDefinition>();
        var relationType = component.Get<RelationDefinition>().RelationType;
        component.Add<Reflective>();

        var entity = ecs.CreateEntity();

        Assert.That(entity.HasRelation(relationType, entity));
    }

    [Test]
    public void Transitive()
    {
        var ecs = World.Create();

        var component = ecs.CreateEntity();
        component.Add<RelationDefinition>();
        var isA = component.Get<RelationDefinition>().RelationType;
        component.Add<Transitive>();

        var vehicule = ecs.CreateEntity();
        var motorVehicule = ecs.CreateEntity();
        motorVehicule.AddRelation(isA, vehicule);
        var landVehicule = ecs.CreateEntity();
        landVehicule.AddRelation(isA, vehicule);
        var car = ecs.CreateEntity();
        car.AddRelation(isA, motorVehicule);
        car.AddRelation(isA, landVehicule);
        var superCar = ecs.CreateEntity();
        superCar.AddRelation(isA, car);
        var electricCar = ecs.CreateEntity();
        electricCar.AddRelation(isA, car);
        var boat = ecs.CreateEntity();
        boat.AddRelation(isA, motorVehicule);

        HashSet<Identifier> expectedLandVehicules = [superCar, electricCar, car];

        var landVehiculeQuery = ecs.GetCachedQueryFor<ParamGroup<Parameter1>>(new RelationComponentIdentifier(landVehicule.Id.ShortId, isA));
        HashSet<Identifier> actualLandVehicules = [];

        landVehiculeQuery.ForEach((Identifier id) =>
        {
            actualLandVehicules.Add(id);
        });

        Assert.That(actualLandVehicules, Is.EqualTo(expectedLandVehicules));
        Assert.That(boat.HasRelation(isA, vehicule));
    }
}
