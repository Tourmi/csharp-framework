using System.Runtime.InteropServices;

namespace Tourmi.EntityComponentSystem.Archetypes.ComponentCollections;

/// <inheritdoc/>
internal class SingleValueComponentCollection<T> : IComponentCollection<T>
{
    private T? _value;

    /// <inheritdoc/>
    public int Count => 1;

    /// <inheritdoc/>
    public ref T? this[int index] => ref _value;

    /// <inheritdoc/>
    public void AddEntry() => throw new NotSupportedException();

    /// <inheritdoc/>
    public void TakeEntryFrom(IComponentCollection originalCollection, int index) => throw new NotSupportedException();

    /// <inheritdoc/>
    public void CopyValueFrom(IComponentCollection originalCollection, int originalIndex, int targetIndex) => throw new NotSupportedException();

    /// <inheritdoc/>
    public void RemoveEntry(int index) => throw new NotSupportedException();

    /// <inheritdoc/>
    public Span<T?> AsSpan() => MemoryMarshal.CreateSpan(ref _value, 1);

    /// <inheritdoc/>
    public void Clear() => throw new NotSupportedException();

    /// <inheritdoc/>
    public ComponentCollectionEnumerator<T> GetEnumerator() => new(this);

    /// <inheritdoc/>
    T? ICovariantComponentCollection<T>.this[int index] => this[index];

    /// <inheritdoc/>
    T? IContravariantComponentCollection<T>.this[int index]
    {
        set => this[index] = value;
    }

    /// <inheritdoc/>
    object? IComponentCollection.GetDebugValue(int index) => this[index];
}
