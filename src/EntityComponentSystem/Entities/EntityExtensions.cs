namespace Tourmi.EntityComponentSystem.Entities;

/// <summary>
/// Extension methods for <see cref="Entity"/>
/// </summary>
public static class EntityExtensions
{
    /// <param name="entity">The entity that will be acted on</param>
    extension<T>(T entity)
        where T : IEntity<T>, allows ref struct
    {
        /// <summary>
        /// Returns the name of the entity, if it has one.
        /// </summary>
        public string? Name => entity.Actions?.Get<Name>(entity).Value;

        /// <summary>
        /// Returns the display name of the entity, it being the entity's <see cref="Name"/> if it has one, 
        /// otherwise returns its <see cref="Entity.Id"/>.
        /// </summary>
        public string DisplayName => entity.Name ?? entity.Id.ToString();

        /// <summary>
        /// Returns <see langword="true"/> if the entity is alive.
        /// </summary>
        public bool IsAlive => entity.Actions?.IsAlive(entity) ?? false;

        /// <summary>
        /// Returns the <paramref name="entity"/> as a regular <see cref="Entity"/>.
        /// </summary>
        public Entity AsEntity() => new(entity.Id, entity.Actions);

        /// <summary>
        /// Adds the component with <paramref name="componentId"/> to the entity.
        /// Does nothing if the entity already has the component.
        /// </summary>
        public void Add(Identifier componentId) => entity.Actions?.Add(entity, componentId);

        /// <summary>
        /// Removes the component with <paramref name="componentId"/> from the entity.
        /// </summary>
        public void Remove(Identifier componentId) => entity.Actions?.Remove(entity, componentId);

        /// <inheritdoc cref="IEntityActions.Has(Identifier, Identifier)"/>
        public bool Has(Identifier componentId) => entity.Actions?.Has(entity, componentId) ?? false;

        /// <inheritdoc cref="IEntityActions.Owns(Identifier, Identifier)"/>
        public bool Owns(Identifier componentId) => entity.Actions?.Owns(entity, componentId) ?? false;

        /// <summary>
        /// Marks the <paramref name="componentId"/> as modified. Should be called when the component value was modified outside of a <c>Set</c> call.
        /// </summary>
        public void Modified(Identifier componentId) => entity.Actions?.Modified(entity, componentId);

        /// <summary>
        /// Kills the entity, deleting its components.
        /// </summary>
        public void Kill() => entity.Actions?.Kill(entity);

        /// <summary>
        /// Enables the entity, which removes the <see cref="Disabled"/> component from the entity.
        /// </summary>
        public void Enable() => entity.Actions?.Remove(entity, FixedIds.Components.Disabled);

        /// <summary>
        /// Disables the entity, which adds the <see cref="Disabled"/> component to the entity.
        /// </summary>
        public void Disable() => entity.Actions?.Add(entity, FixedIds.Components.Disabled);
    }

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
