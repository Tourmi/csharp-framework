using Tourmi.EntityComponentSystem.Queries.Parameters;

namespace Tourmi.EntityComponentSystem.Entities;

/// <summary>
/// Extension methods for <see cref="ComponentEntity"/>
/// </summary>
public static class ComponentEntityExtensions
{
    /// <param name="component">This component</param>
    extension(ComponentEntity component)
    {
        /// <summary>
        /// Adds the on-add <paramref name="action"/> to the <paramref name="component"/>, creating a new entity containing the given <paramref name="action"/> as their <see cref="EventActionSystem"/>.
        /// </summary>
        public ComponentEntity OnAdd(EventActionSystem.EventAction action)
        {
            if (component.Actions is null)
            {
                throw new InvalidOperationException("Cannot add on-add action to an invalid entity.");
            }

            var actionSystem = component.Actions.CreateEntity();
            actionSystem.Set<EventActionSystem>(new(action.ThrowIfNull()));

            component.AddRelation(BuiltInRelationType.OnAdd, actionSystem);

            return component;
        }

        /// <summary>
        /// Adds the on-modified <paramref name="action"/> to the <paramref name="component"/>, creating a new entity containing the given <paramref name="action"/> as their <see cref="EventActionSystem"/>.
        /// </summary>
        public ComponentEntity OnModified(EventActionSystem.EventAction action)
        {
            if (component.Actions is null)
            {
                throw new InvalidOperationException("Cannot add on-modified action to an invalid entity.");
            }

            var actionSystem = component.Actions.CreateEntity();
            actionSystem.Set<EventActionSystem>(new(action.ThrowIfNull()));

            component.AddRelation(BuiltInRelationType.OnModified, actionSystem);

            return component;
        }

        /// <summary>
        /// Adds the on-remove <paramref name="action"/> to the <paramref name="component"/>, creating a new entity containing the given <paramref name="action"/> as their <see cref="EventActionSystem"/>.
        /// </summary>
        public ComponentEntity OnRemove(EventActionSystem.EventAction action)
        {
            if (component.Actions is null)
            {
                throw new InvalidOperationException("Cannot add on-remove action to an invalid entity.");
            }

            var actionSystem = component.Actions.CreateEntity();
            actionSystem.Set<EventActionSystem>(new(action.ThrowIfNull()));

            component.AddRelation(BuiltInRelationType.OnRemove, actionSystem);

            return component;
        }

        /// <summary>
        /// When an entity with this <paramref name="component"/> gets extended, inherit this component.
        /// </summary>
        public ComponentEntity OnExtendInherit()
        {
            if (component.Actions is null)
            {
                throw new InvalidOperationException("Cannot set OnExtend action for an invalid entity.");
            }

            component.Add(FixedIds.Events.OnExtendInherit);

            return component;
        }

        /// <summary>
        /// When an entity with this <paramref name="component"/> gets extended, copy this component to the extending entity.
        /// </summary>
        public ComponentEntity OnExtendCopy()
        {
            if (component.Actions is null)
            {
                throw new InvalidOperationException("Cannot set OnExtend action for an invalid entity.");
            }

            component.Add(FixedIds.Events.OnExtendCopy);

            return component;
        }

        /// <summary>
        /// When an entity with this <paramref name="component"/> gets extended, ignore this component.
        /// </summary>
        public ComponentEntity OnExtendIgnore()
        {
            if (component.Actions is null)
            {
                throw new InvalidOperationException("Cannot set OnExtend action for an invalid entity.");
            }

            component.Add(FixedIds.Events.OnExtendIgnore);

            return component;
        }

        /// <summary>
        /// Excludes entities which have this <paramref name="component"/> from queries by default.
        /// <see cref="Allow{T}"/> may be used to still include the entity in queries.
        /// </summary>
        /// <remarks>
        /// Note that any queries created before calling this function will need their cache purged for them to start excluding the component.
        /// </remarks>
        public ComponentEntity ExcludeFromQueries()
        {
            if (component.Actions is null)
            {
                throw new InvalidOperationException("Cannot add ExcludeFromQueries to an invalid entity.");
            }

            component.Add(FixedIds.Components.ExcludedFromQueries);

            return component;
        }

        /// <summary>
        /// If the <paramref name="component"/> has the <see cref="ExcludedFromQueries"/>, removes it, 
        /// allowing entities with that <paramref name="component"/> to once again be included in queries.
        /// </summary>
        /// <remarks>
        /// Note that any queries created before calling this function will need their cache purged for them to start including entities that have the component.
        /// </remarks>
        public ComponentEntity IncludeInQueries()
        {
            if (component.Actions is null)
            {
                throw new InvalidOperationException("Cannot remove ExcludeFromQueries from an invalid entity.");
            }

            component.Remove(FixedIds.Components.ExcludedFromQueries);

            return component;
        }
    }

    /// <param name="entity">The entity that will be acted on</param>
    extension(ComponentEntity entity)
    {
        /// <summary>
        /// Adds the component of type <typeparamref name="TComponent"/> to the entity.
        /// Does nothing if the entity already has the component.
        /// </summary>
        public void Add<TComponent>() => entity.Actions?.Add<TComponent>(entity);

        /// <summary>
        /// Removes the <typeparamref name="TComponent"/> from the entity.
        /// </summary>
        public void Remove<TComponent>() => entity.Actions?.Remove<TComponent>(entity);

        /// <summary>
        /// Returns a readonly copy of the <typeparamref name="TComponent"/> from the entity.
        /// Will throw if the entity does not contain the <typeparamref name="TComponent"/>.
        /// </summary>
        public TComponent? Get<TComponent>() => entity.Actions is null ? default : entity.Actions.Get<TComponent>(entity);

        /// <summary>
        /// Returns a readonly copy of the <typeparamref name="TComponent"/> with <paramref name="componentId"/> from the <paramref name="entity"/>.
        /// Will throw if the entity does not contain a component with the given <paramref name="componentId"/>.
        /// </summary>
        public TComponent? Get<TComponent>(Identifier componentId) => entity.Actions is null ? default : entity.Actions.Get<TComponent>(entity, componentId);

        /// <summary>
        /// Returns the <typeparamref name="TComponent"/> from the entity.
        /// Will throw if the entity does not contain the <typeparamref name="TComponent"/>.
        /// </summary>
        public ref TComponent? GetMutable<TComponent>()
        {
            if (entity.Actions is null)
            {
                EntityInvalidException.ThrowEntityUninitialized(entity);
            }

            return ref entity.Actions.GetMutable<TComponent>(entity);
        }

        /// <summary>
        /// Returns the <typeparamref name="TComponent"/> with <paramref name="componentId"/> from the <paramref name="entity"/>.
        /// Will throw if the entity does not contain a component with the given <paramref name="componentId"/>.
        /// </summary>
        public ref TComponent? GetMutable<TComponent>(Identifier componentId)
        {
            if (entity.Actions is null)
            {
                EntityInvalidException.ThrowEntityUninitialized(entity);
            }

            return ref entity.Actions.GetMutable<TComponent>(entity, componentId);
        }

        /// <summary>
        /// Returns <see langword="true"/> if the entity contains the given component.
        /// </summary>
        public bool Has<TComponent>() => entity.Actions?.Has<TComponent>(entity) ?? false;

        /// <summary>
        /// Sets the <paramref name="value"/> of the component represented by the same given type for the entity, adding it if the entity did not contain it.
        /// </summary>
        public void Set<TValue>(TValue value) => entity.Actions?.Set(entity, value);

        /// <summary>
        /// Sets the <paramref name="value"/> of the component represented by the type <typeparamref name="TComponent"/> for the entity, adding it if the entity did not contain it.
        /// </summary>
        public void Set<TComponent, TValue>(TValue value)
        {
            if (entity.Actions is null)
            {
                return;
            }

            entity.Set(entity.Actions.GetEntityForType<TComponent>().Id, value);
        }

        /// <summary>
        /// Sets the <paramref name="value"/> of the component with <paramref name="componentId"/> for the entity, adding it if the entity did not contain it.
        /// </summary>
        public void Set<TValue>(Identifier componentId, TValue value) => entity.Actions?.Set(entity, componentId, value);
    }
}
