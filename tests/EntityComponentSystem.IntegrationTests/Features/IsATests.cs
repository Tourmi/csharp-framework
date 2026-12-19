namespace Tourmi.EntityComponentSystem.Features;

[TestFixture]
internal class IsATests
{
    [Test]
    public void DirectAccessInherit()
    {
        var ecs = World.Create();

        var component = ecs.CreateComponent<int>().OnExtendInherit();

        var superSuperEntity = ecs.CreateEntity();
        ecs.Set(superSuperEntity, component, 1);

        var superEntity = ecs.CreateEntity();
        superEntity.AddIsA(superSuperEntity);

        var entity = ecs.CreateEntity();
        entity.AddIsA(superEntity);

        Assert.That(entity.Has(component));
        Assert.That(entity.Owns(component), Is.False);
        Assert.That(ecs.Get<int>(entity, component), Is.EqualTo(1));

        ecs.GetMutable<int>(entity, component) = 2;
        Assert.That(ecs.Get<int>(entity, component), Is.EqualTo(2));

        ecs.Set<int>(entity, component, 3);

        Assert.That(entity.Owns(component));
        Assert.That(ecs.Get<int>(entity, component), Is.EqualTo(3));
        Assert.That(ecs.Get<int>(superSuperEntity, component), Is.EqualTo(2));

        ecs.Remove(entity, component);

        Assert.That(entity.Has(component));
        Assert.That(entity.Owns(component), Is.False);
        Assert.That(ecs.Get<int>(entity, component), Is.EqualTo(2));
    }

    [Test]
    public void DirectAccessCopy()
    {
        var ecs = World.Create();

        var component = ecs.CreateComponent<int>().OnExtendCopy();

        var superSuperEntity = ecs.CreateEntity();
        ecs.Set(superSuperEntity, component, 1);

        var superEntity = ecs.CreateEntity();
        superEntity.AddIsA(superSuperEntity);

        var entity = ecs.CreateEntity();
        entity.AddIsA(superEntity);

        Assert.That(entity.Owns(component));
        Assert.That(ecs.Get<int>(entity, component), Is.EqualTo(1));

        ecs.GetMutable<int>(entity, component) = 2;
        Assert.That(ecs.Get<int>(entity, component), Is.EqualTo(2));
        Assert.That(ecs.Get<int>(superSuperEntity, component), Is.EqualTo(1));

        ecs.Set<int>(entity, component, 3);

        Assert.That(ecs.Get<int>(entity, component), Is.EqualTo(3));
        Assert.That(ecs.Get<int>(superSuperEntity, component), Is.EqualTo(1));

        ecs.Remove(entity, component);

        Assert.That(entity.Has(component), Is.False);
    }

    [Test]
    public void DirectAccessCopyDefaultBehavior()
    {
        var ecs = World.Create();

        var component = ecs.CreateComponent<int>();

        var superSuperEntity = ecs.CreateEntity();
        ecs.Set(superSuperEntity, component, 1);

        var superEntity = ecs.CreateEntity();
        superEntity.AddIsA(superSuperEntity);

        var entity = ecs.CreateEntity();
        entity.AddIsA(superEntity);

        Assert.That(entity.Owns(component));
        Assert.That(ecs.Get<int>(entity, component), Is.EqualTo(1));

        ecs.GetMutable<int>(entity, component) = 2;
        Assert.That(ecs.Get<int>(entity, component), Is.EqualTo(2));
        Assert.That(ecs.Get<int>(superSuperEntity, component), Is.EqualTo(1));

        ecs.Set<int>(entity, component, 3);

        Assert.That(ecs.Get<int>(entity, component), Is.EqualTo(3));
        Assert.That(ecs.Get<int>(superSuperEntity, component), Is.EqualTo(1));

        ecs.Remove(entity, component);

        Assert.That(entity.Has(component), Is.False);
    }

    [Test]
    public void DirectAccessIgnore()
    {
        var ecs = World.Create();

        var component = ecs.CreateComponent<int>().OnExtendIgnore();

        var superSuperEntity = ecs.CreateEntity();
        ecs.Set(superSuperEntity, component, 1);

        var superEntity = ecs.CreateEntity();
        superEntity.AddIsA(superSuperEntity);

        var entity = ecs.CreateEntity();
        entity.AddIsA(superEntity);

        Assert.That(entity.Has(component), Is.False);

        ecs.Set<int>(entity, component, 3);

        Assert.That(ecs.Get<int>(entity, component), Is.EqualTo(3));
        Assert.That(ecs.Get<int>(superSuperEntity, component), Is.EqualTo(1));

        ecs.Remove(entity, component);

        Assert.That(entity.Has(component), Is.False);
    }

    [Test]
    public void QueryInheritance()
    {
        var ecs = World.Create();

        var component = new ComponentEntity(ecs.GetEntityForType<int>(), ecs).OnExtendInherit();

        var superSuperEntity = ecs.CreateEntity("Super Super Entity");
        ecs.Set(superSuperEntity, component, 1);
        var superSuperEntityId = superSuperEntity.Id;

        var superEntity = ecs.CreateEntity("Super Entity");
        superEntity.AddIsA(superSuperEntity);
        var superEntityId = superEntity.Id;

        var entity = ecs.CreateEntity("Entity");
        entity.AddIsA(superEntity);
        var entityId = entity.Id;

        var wasSuperEntityProcessed = false;
        var wasEntityProcessed = false;
        ecs.GetCachedQueryFor<ParamGroup<Identifier, int, Relation<IsA, Parameter1>>>(superSuperEntityId).ForEach((Identifier id, int value) =>
        {
            if (id == superEntityId)
            {
                wasSuperEntityProcessed = true;
                Assert.That(value, Is.EqualTo(1));
            }
            else if (id == entityId)
            {
                wasEntityProcessed = true;
                Assert.That(value, Is.EqualTo(1));
            }
        });

        Assert.Multiple(() =>
        {
            Assert.That(wasEntityProcessed, Is.True);
            Assert.That(wasSuperEntityProcessed, Is.True);
        });
    }

    [Test]
    public void QueryModifyArchetypes()
    {
        var ecs = World.Create();

        var component = new ComponentEntity(ecs.GetEntityForType<int>(), ecs).OnExtendInherit();

        var superSuperEntity = ecs.CreateEntity("Super Super Entity");
        ecs.Set(superSuperEntity, component, 1);
        var superSuperEntityId = superSuperEntity.Id;

        var superEntity = ecs.CreateEntity("Super Entity");
        superEntity.AddIsA(superSuperEntity);
        var superEntityId = superEntity.Id;

        var entity = ecs.CreateEntity("Entity");
        entity.AddIsA(superEntity);
        var entityId = entity.Id;

        var wasSuperSuperEntityProcessed = false;
        var wasSuperEntityProcessed = false;
        var wasEntityProcessed = false;
        ecs.GetCachedQueryFor<ParamGroup<Identifier, int>>().ForEach((Identifier id, int value) =>
        {
            if (id == superSuperEntityId)
            {
                wasSuperSuperEntityProcessed = true;
                Assert.That(value, Is.EqualTo(1));
            }
            else if (id == superEntityId)
            {
                wasSuperEntityProcessed = true;
                Assert.That(value, Is.EqualTo(1));
            }
            else if (id == entityId)
            {
                wasEntityProcessed = true;
                Assert.That(value, Is.EqualTo(1));
            }
        });

        Assert.Multiple(() =>
        {
            Assert.That(wasSuperSuperEntityProcessed, Is.True);
            Assert.That(wasSuperEntityProcessed, Is.True);
            Assert.That(wasEntityProcessed, Is.True);
        });

        superSuperEntity.Remove<int>();
        superEntity.Set(2);

        wasSuperSuperEntityProcessed = false;
        wasSuperEntityProcessed = false;
        wasEntityProcessed = false;
        ecs.GetCachedQueryFor<ParamGroup<Identifier, int>>().ForEach((Identifier id, int value) =>
        {
            if (id == superSuperEntityId)
            {
                wasSuperSuperEntityProcessed = true;
            }
            else if (id == superEntityId)
            {
                wasSuperEntityProcessed = true;
                Assert.That(value, Is.EqualTo(2));
            }
            else if (id == entityId)
            {
                wasEntityProcessed = true;
                Assert.That(value, Is.EqualTo(2));
            }
        });

        Assert.Multiple(() =>
        {
            Assert.That(wasSuperSuperEntityProcessed, Is.False);
            Assert.That(wasSuperEntityProcessed, Is.True);
            Assert.That(wasEntityProcessed, Is.True);
        });

        superEntity.Remove<int>();
        entity.Set(3);

        wasSuperSuperEntityProcessed = false;
        wasSuperEntityProcessed = false;
        wasEntityProcessed = false;
        ecs.GetCachedQueryFor<ParamGroup<Identifier, int>>().ForEach((Identifier id, int value) =>
        {
            if (id == superSuperEntityId)
            {
                wasSuperSuperEntityProcessed = true;
            }
            else if (id == superEntityId)
            {
                wasSuperEntityProcessed = true;
            }
            else if (id == entityId)
            {
                wasEntityProcessed = true;
                Assert.That(value, Is.EqualTo(3));
            }
        });

        Assert.Multiple(() =>
        {
            Assert.That(wasSuperSuperEntityProcessed, Is.False);
            Assert.That(wasSuperEntityProcessed, Is.False);
            Assert.That(wasEntityProcessed, Is.True);
        });

        superSuperEntity.Set(4);

        wasSuperSuperEntityProcessed = false;
        wasSuperEntityProcessed = false;
        wasEntityProcessed = false;
        ecs.GetCachedQueryFor<ParamGroup<Identifier, int>>().ForEach((Identifier id, int value) =>
        {
            if (id == superSuperEntityId)
            {
                wasSuperSuperEntityProcessed = true;
                Assert.That(value, Is.EqualTo(4));
            }
            else if (id == superEntityId)
            {
                wasSuperEntityProcessed = true;
                Assert.That(value, Is.EqualTo(4));
            }
            else if (id == entityId)
            {
                wasEntityProcessed = true;
                Assert.That(value, Is.EqualTo(3));
            }
        });

        Assert.Multiple(() =>
        {
            Assert.That(wasSuperSuperEntityProcessed, Is.True);
            Assert.That(wasSuperEntityProcessed, Is.True);
            Assert.That(wasEntityProcessed, Is.True);
        });

        entity.Remove<int>();
        superSuperEntity.Remove<int>();

        wasSuperSuperEntityProcessed = false;
        wasSuperEntityProcessed = false;
        wasEntityProcessed = false;
        ecs.GetCachedQueryFor<ParamGroup<Identifier, int>>().ForEach((Identifier id, int value) =>
        {
            if (id == superSuperEntityId)
            {
                wasSuperSuperEntityProcessed = true;
            }
            else if (id == superEntityId)
            {
                wasSuperEntityProcessed = true;
            }
            else if (id == entityId)
            {
                wasEntityProcessed = true;
            }
        });

        Assert.Multiple(() =>
        {
            Assert.That(wasSuperSuperEntityProcessed, Is.False);
            Assert.That(wasSuperEntityProcessed, Is.False);
            Assert.That(wasEntityProcessed, Is.False);
        });
    }
}
