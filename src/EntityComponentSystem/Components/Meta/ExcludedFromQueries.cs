namespace Tourmi.EntityComponentSystem.Components.Meta;

/// <summary>
/// Components marked with this tag will automatically make any queries exclude entities which have the marked component.
/// This tag is not inherited.
/// </summary>
[TagComponent]
public readonly struct ExcludedFromQueries;
