namespace Tourmi.EntityComponentSystem.Entities;

/// <summary>
/// Extension methods for <see cref="Entity"/> that allow adding relations.
/// </summary>
public static class EntityRelationExtensions
{
    /// <param name="entity">The entity that will be acted on</param>
    extension<T>(T entity)
        where T : IEntity<T>, allows ref struct
    {
        /// <summary>
        /// Adds the given <paramref name="relationType"/> with the given <paramref name="targetEntity"/> to the <paramref name="entity"/>.
        /// </summary>
        public void AddRelation(BuiltInRelationType relationType, Identifier targetEntity) => entity.AddRelation((ushort)relationType, targetEntity);

        /// <summary>
        /// Adds the given <paramref name="relationType"/> with the given <paramref name="targetEntity"/> to the <paramref name="entity"/>.
        /// </summary>
        public void AddRelation(ushort relationType, Identifier targetEntity) => entity.Actions?.Add(entity.Id, new RelationIdentifier(targetEntity.ShortId, relationType));

        /// <summary>
        /// Removes the given <paramref name="relationType"/> with the given <paramref name="targetEntity"/> from the <paramref name="entity"/>.
        /// </summary>
        public void RemoveRelation(BuiltInRelationType relationType, Identifier targetEntity) => entity.RemoveRelation((ushort)relationType, targetEntity);

        /// <summary>
        /// Removes the given <paramref name="relationType"/> with the given <paramref name="targetEntity"/> from the <paramref name="entity"/>.
        /// </summary>
        public void RemoveRelation(ushort relationType, Identifier targetEntity) => entity.Actions?.Remove(entity.Id, new RelationIdentifier(targetEntity.ShortId, relationType));

        /// <summary>
        /// Returns <see langword="true"/> if the <paramref name="entity"/> has a relation of type <paramref name="relationType"/> with the <paramref name="targetEntity"/>.
        /// </summary>
        public bool HasRelation(BuiltInRelationType relationType, Identifier targetEntity) => entity.Actions?.Has(entity, new RelationIdentifier(targetEntity.ShortId, relationType)) ?? false;

        /// <summary>
        /// Returns <see langword="true"/> if the <paramref name="entity"/> has a relation of type <paramref name="relationType"/> with the <paramref name="targetEntity"/>.
        /// </summary>
        public bool HasRelation(ushort relationType, Identifier targetEntity) => entity.Actions?.Has(entity, new RelationIdentifier(targetEntity.ShortId, relationType)) ?? false;

        /// <summary>
        /// Returns the Id of the target of the relation of type <paramref name="relationType"/> for the <paramref name="entity"/>, if it has such a relation.
        /// Otherwise returns an invalid Id.
        /// </summary>
        public Identifier GetRelationTarget(BuiltInRelationType relationType) => entity.GetRelationTarget((byte)relationType);

        /// <summary>
        /// Returns the Id of the target of the relation of type <paramref name="relationType"/> for the <paramref name="entity"/>, if it has such a relation.
        /// Otherwise returns an invalid Id.
        /// </summary>
        public Identifier GetRelationTarget(ushort relationType) => entity.Actions?.GetRelationTarget(entity, relationType) ?? default;

        /// <summary>
        /// The entity is a <paramref name="baseEntity"/>.
        /// </summary>
        public void AddIsA(Identifier baseEntity) => entity.AddRelation(BuiltInRelationType.IsA, baseEntity);

        /// <summary>
        /// The entity depends on the given <paramref name="dependency"/>.
        /// </summary>
        public void AddDependsOn(Identifier dependency) => entity.AddRelation(BuiltInRelationType.DependsOn, dependency);

        /// <summary>
        /// The entity is a child of <paramref name="parent"/>
        /// </summary>
        public void AddChildOf(Identifier parent) => entity.AddRelation(BuiltInRelationType.ChildOf, parent);

        /// <summary>
        /// The entity is an instance of the given <paramref name="baseEntity"/>
        /// </summary>
        public void AddInstanceOf(Identifier baseEntity) => entity.AddRelation(BuiltInRelationType.InstanceOf, baseEntity);

        /// <summary>
        /// The entity is subscribed to the <paramref name="target"/>
        /// </summary>
        public void AddSubscribedTo(Identifier target) => entity.AddRelation(BuiltInRelationType.SubscribedTo, target);
    }

    /// <param name="entity">The entity that will be acted on</param>
    extension(Entity entity)
    {
        /// <summary>
        /// Adds the given <typeparamref name="TRelation"/> with the <typeparamref name="TTarget"/> to the <paramref name="entity"/>.
        /// </summary>
        public void AddRelation<TRelation, TTarget>() => entity.Actions?.Add<Relation<TRelation, TTarget>>(entity.Id);

        /// <summary>
        /// Removes the given <typeparamref name="TRelation"/> with the <typeparamref name="TTarget"/> from the <paramref name="entity"/>.
        /// </summary>
        public void RemoveRelation<TRelation, TTarget>() => entity.Actions?.Remove<Relation<TRelation, TTarget>>(entity.Id);

        /// <summary>
        /// Returns <see langword="true"/> if the <paramref name="entity"/> has a relation of type <typeparamref name="TRelation"/> with the <typeparamref name="TTarget"/>.
        /// </summary>
        public bool HasRelation<TRelation, TTarget>() => entity.Actions?.Has<Relation<TRelation, TTarget>>(entity) ?? false;

        /// <summary>
        /// Returns the Id of the target of the relation of type <typeparamref name="TRelation"/> for the <paramref name="entity"/>, if it has such a relation.
        /// Otherwise returns an invalid Id.
        /// </summary>
        public Identifier GetRelationTarget<TRelation>() => entity.GetRelationTarget(entity.Actions?.GetEntityForType<TRelation>().Get<RelationDefinition>().RelationType ?? default);

        /// <summary>
        /// The entity is a <typeparamref name="TTarget"/>.
        /// </summary>
        public void AddIsA<TTarget>() => entity.AddRelation<IsA, TTarget>();

        /// <summary>
        /// The entity depends on <typeparamref name="TTarget"/>
        /// </summary>
        public void AddDependsOn<TTarget>() => entity.AddRelation<DependsOn, TTarget>();

        /// <summary>
        /// The entity is a child of <typeparamref name="TTarget"/>
        /// </summary>
        public void AddChildOf<TTarget>() => entity.AddRelation<ChildOf, TTarget>();

        /// <summary>
        /// The entity is an instance of <typeparamref name="TTarget"/>
        /// </summary>
        public void AddInstanceOf<TTarget>() => entity.AddRelation<InstanceOf, TTarget>();

        /// <summary>
        /// The entity is subscribed to <typeparamref name="TTarget"/>
        /// </summary>
        public void AddSubscribedTo<TTarget>() => entity.AddRelation<SubscribedTo, TTarget>();
    }
}
