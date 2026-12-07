namespace Tourmi.EntityComponentSystem.Components.Tags;

/// <summary>
/// Entities with this component will be considered disabled.
/// They will not be returned by queries, unless the query specifically allows it.
/// </summary>
[TagComponent]
public readonly struct Disabled;
