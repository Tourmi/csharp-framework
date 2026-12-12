namespace Tourmi.EntityComponentSystem;

[ComponentRelationType(RelationId)]
internal readonly record struct Requires(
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
