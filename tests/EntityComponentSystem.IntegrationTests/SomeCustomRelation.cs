namespace Tourmi.EntityComponentSystem;

[ComponentRelationType(RelationId)]
[TagComponent]
internal record struct SomeCustomRelation()
{
    internal const ushort RelationId = 256;
}
