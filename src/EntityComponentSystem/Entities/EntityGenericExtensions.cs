namespace Tourmi.EntityComponentSystem.Entities;

/// <summary>
/// Extension methods that work for any <see cref="IEntity{T}"/>.
/// </summary>
public static class EntityGenericExtensions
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
        /// Sets the <paramref name="value"/> of the component represented by the same given type for the entity, adding it if the entity did not contain it.
        /// </summary>
        public void Set<TValue>(TValue value) => entity.Actions?.Set(entity, value);

        /// <summary>
        /// Sets the <paramref name="value"/> of the component with <paramref name="componentId"/> for the entity, adding it if the entity did not contain it.
        /// </summary>
        public void Set<TValue>(Identifier componentId, TValue value) => entity.Actions?.Set(entity, componentId, value);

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
}
