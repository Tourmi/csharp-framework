namespace Tourmi.EntityComponentSystem.Relations;

/// <summary>
/// Extension methods for <see cref="BuiltInRelationType"/>
/// </summary>
public static class BuiltInRelationTypeExtensions
{
    extension(BuiltInRelationType value)
    {
        /// <summary>
        /// Returns a <see cref="RelationIdentifier"/> with the given <paramref name="target"/> from the given relation type.
        /// </summary>
        public RelationIdentifier WithTarget(Identifier target)
            => new(target.ShortId, value);
    }
}
