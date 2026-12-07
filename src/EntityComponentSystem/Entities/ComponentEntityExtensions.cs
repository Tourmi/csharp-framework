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
        /// Returns the <paramref name="component"/> as a regular entity.
        /// </summary>
        public Entity AsEntity() => component;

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

            component.AsEntity().AddRelation(BuiltInRelationType.OnAdd, actionSystem);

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

            component.AsEntity().AddRelation(BuiltInRelationType.OnModified, actionSystem);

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

            component.AsEntity().AddRelation(BuiltInRelationType.OnRemove, actionSystem);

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

            component.AsEntity().AddRelation<OnExtend, Inherit>();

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

            component.AsEntity().AddRelation<OnExtend, Copy>();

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

            component.AsEntity().AddRelation<OnExtend, Ignore>();

            return component;
        }

        /// <summary>
        /// Excludes entities which have this <paramref name="component"/> from queries by default.
        /// <see cref="Include{T}"/> may be used to still include the entity in queries.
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

            component.AsEntity().Add(FixedIds.Components.ExcludedFromQueries);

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

            component.AsEntity().Remove(FixedIds.Components.ExcludedFromQueries);

            return component;
        }
    }
}
