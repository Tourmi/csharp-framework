namespace Tourmi.EntityComponentSystem.Features;

[TestFixture]
internal class ExcludeFromQueriesTests
{
    [Test]
    public void ExcludedByDefault()
    {
        var ecs = World.Create();

        var component = new ComponentEntity(ecs.GetEntityForType<int>(), ecs).ExcludeFromQueries();

        var excludedEntity = ecs.CreateEntity();
        excludedEntity.Set(1);
        excludedEntity.Set(2.5f);
        var excludedEntityId = excludedEntity.Id;

        var otherEntity = ecs.CreateEntity();
        otherEntity.Set(3.5f);
        var otherEntityId = otherEntity.Id;

        var wasExcludedEntityProcessed = false;
        var wasOtherEntityProcessed = false;
        ecs.GetCachedQueryFor<ParamGroup<float>>().ForEach((Entity entity, float val) =>
        {
            if (entity.Id == excludedEntityId)
            {
                wasExcludedEntityProcessed = true;
            }

            if (entity.Id == otherEntityId)
            {
                wasOtherEntityProcessed = true;
            }
        });

        Assert.Multiple(() =>
        {
            Assert.That(wasExcludedEntityProcessed, Is.False);
            Assert.That(wasOtherEntityProcessed, Is.True);
        });
    }

    [Test]
    public void ReincludeComponent()
    {
        var ecs = World.Create();

        var component = new ComponentEntity(ecs.GetEntityForType<int>(), ecs).ExcludeFromQueries();

        var excludedEntity = ecs.CreateEntity("Excluded Entity");
        excludedEntity.Set(1);
        excludedEntity.Set(2.5f);
        var excludedEntityId = excludedEntity.Id;

        var otherEntity = ecs.CreateEntity("Other Entity");
        otherEntity.Set(3.5f);
        var otherEntityId = otherEntity.Id;
        var query = ecs.GetCachedQueryFor<ParamGroup<float>>();

        var wasExcludedEntityProcessed = false;
        var wasOtherEntityProcessed = false;
        query.ForEach((Entity entity, float val) =>
        {
            if (entity.Id == excludedEntityId)
            {
                wasExcludedEntityProcessed = true;
            }

            if (entity.Id == otherEntityId)
            {
                wasOtherEntityProcessed = true;
            }
        });

        Assert.Multiple(() =>
        {
            Assert.That(wasExcludedEntityProcessed, Is.False);
            Assert.That(wasOtherEntityProcessed, Is.True);
        });

        _ = component.IncludeInQueries();
        query.PurgeCache();

        wasExcludedEntityProcessed = false;
        wasOtherEntityProcessed = false;
        query.ForEach((Entity entity, float val) =>
        {
            if (entity.Id == excludedEntityId)
            {
                wasExcludedEntityProcessed = true;
            }

            if (entity.Id == otherEntityId)
            {
                wasOtherEntityProcessed = true;
            }
        });

        Assert.Multiple(() =>
        {
            Assert.That(wasExcludedEntityProcessed, Is.True);
            Assert.That(wasOtherEntityProcessed, Is.True);
        });
    }

    [Test]
    public void CanManuallyInclude()
    {
        var ecs = World.Create();

        var component = new ComponentEntity(ecs.GetEntityForType<int>(), ecs).ExcludeFromQueries();

        var excludedEntity = ecs.CreateEntity();
        excludedEntity.Set(1);
        excludedEntity.Set(2.5f);
        var excludedEntityId = excludedEntity.Id;

        var otherEntity = ecs.CreateEntity();
        otherEntity.Set(3.5f);
        var otherEntityId = otherEntity.Id;

        var wasExcludedEntityProcessed = false;
        var wasOtherEntityProcessed = false;
        ecs.GetCachedQueryFor<ParamGroup<float, Include<int>>>().ForEach((Entity entity, float val) =>
        {
            if (entity.Id == excludedEntityId)
            {
                wasExcludedEntityProcessed = true;
            }

            if (entity.Id == otherEntityId)
            {
                wasOtherEntityProcessed = true;
            }
        });

        Assert.Multiple(() =>
        {
            Assert.That(wasExcludedEntityProcessed, Is.True);
            Assert.That(wasOtherEntityProcessed, Is.True);
        });
    }

    [Test]
    public void CanRequire()
    {
        var ecs = World.Create();

        var component = new ComponentEntity(ecs.GetEntityForType<int>(), ecs).ExcludeFromQueries();

        var excludedEntity = ecs.CreateEntity();
        excludedEntity.Set(1);
        excludedEntity.Set(2.5f);
        var excludedEntityId = excludedEntity.Id;

        var otherEntity = ecs.CreateEntity();
        otherEntity.Set(3.5f);
        var otherEntityId = otherEntity.Id;

        var wasExcludedEntityProcessed = false;
        var wasOtherEntityProcessed = false;
        ecs.GetCachedQueryFor<ParamGroup<float, int>>().ForEach((Entity entity, float val) =>
        {
            if (entity.Id == excludedEntityId)
            {
                wasExcludedEntityProcessed = true;
            }

            if (entity.Id == otherEntityId)
            {
                wasOtherEntityProcessed = true;
            }
        });

        Assert.Multiple(() =>
        {
            Assert.That(wasExcludedEntityProcessed, Is.True);
            Assert.That(wasOtherEntityProcessed, Is.False);
        });
    }

    [Test]
    public void IsNotInherited()
    {
        var ecs = World.Create();

        var parentComponent = ecs.CreateEntity();
        parentComponent.Add<ExcludedFromQueries>();
        var component = new ComponentEntity(ecs.GetEntityForType<int>(), ecs);
        component.AsEntity().IsA(parentComponent);

        var excludedEntity = ecs.CreateEntity();
        excludedEntity.Set(1);
        excludedEntity.Set(2.5f);
        var excludedEntityId = excludedEntity.Id;

        var otherEntity = ecs.CreateEntity();
        otherEntity.Set(3.5f);
        var otherEntityId = otherEntity.Id;

        var wasExcludedEntityProcessed = false;
        var wasOtherEntityProcessed = false;
        ecs.GetCachedQueryFor<ParamGroup<float>>().ForEach((Entity entity, float val) =>
        {
            if (entity.Id == excludedEntityId)
            {
                wasExcludedEntityProcessed = true;
            }

            if (entity.Id == otherEntityId)
            {
                wasOtherEntityProcessed = true;
            }
        });

        Assert.Multiple(() =>
        {
            Assert.That(wasExcludedEntityProcessed, Is.True);
            Assert.That(wasOtherEntityProcessed, Is.True);
        });
    }
}
