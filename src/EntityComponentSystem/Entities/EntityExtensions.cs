namespace Tourmi.EntityComponentSystem.Entities;

/// <summary>
/// Extension methods for <see cref="Entity"/>
/// </summary>
public static class EntityExtensions
{
    /// <param name="entity">The entity that will be acted on</param>
    extension(Entity entity)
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
    }
}
