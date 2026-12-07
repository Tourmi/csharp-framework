using MovedEntity = (Tourmi.EntityComponentSystem.Ids.Identifier Id, int NewIndex);

namespace Tourmi.EntityComponentSystem.Archetypes;

/// <summary>
/// Contains all of the entities and their archetypes, and allows for operations on entities.
/// </summary>
/// <remarks>
/// No validation is done at any point for any component operations within this class.
/// Make sure to always pass-in proper information
/// </remarks>
internal class EntityArchetypeCollection
{
    /// <summary>
    /// Raised when a new archetype is created.
    /// </summary>
    public event Action<Archetype>? ArchetypeAdded;

    /// <summary>
    /// Raised when an archetype is deleted. (Usually when reclaiming free space)
    /// </summary>
    public event Action<Archetype>? ArchetypeRemoved;

    private readonly LazyPagedArray<ArchetypeEntityEntry> _entities;
    private readonly IdentifiersToArchetypeDictionary _archetypes;
    private readonly Dictionary<Identifier, HashSet<Action>> _entityChangedArchetypeHandlers;

    public EntityArchetypeCollection(uint initialCapacity = 0x1000)
    {
        _entities = new();
        _entities.EnsureCapacity(initialCapacity);
        _archetypes = new(this);
        _entityChangedArchetypeHandlers = [];

        _archetypes.ArchetypeAdded += a => ArchetypeAdded?.Invoke(a);
        _archetypes.ArchetypeRemoved += a => ArchetypeRemoved?.Invoke(a);
    }

    /// <summary>
    /// Mapping from components to their archetypes.
    /// </summary>
    internal IdentifiersToArchetypeDictionary ComponentsToArchetypes => _archetypes;

    /// <summary>
    /// Creates a new entity and inserts it into the empty archetype
    /// </summary>
    public void Create(Identifier id) => _entities[id] = _archetypes.EmptyArchetype.AddEntity(id);

    /// <summary>
    /// Returns <see langword="true"/> if the entity associated to the given <paramref name="id"/> is alive.
    /// </summary>
    public bool IsAlive(Identifier id) => _entities[id].Archetype is not null;

    /// <summary>
    /// Kills the entity with the given <paramref name="entityId"/>
    /// </summary>
    public void Kill(Identifier entityId)
    {
        var movedEntity = _entities[entityId].Remove();
        ProcessMovedEntity(movedEntity);
    }

    /// <summary>
    /// Adds the component to the entity.
    /// Note that this does not check if the entity already has the component.
    /// </summary>
    public void AddComponent(Identifier entityId, Identifier componentId, Type? dataType)
    {
        var movedEntity = _entities[entityId].AddComponent(componentId, dataType);
        ProcessMovedEntity(movedEntity);
        if (_entityChangedArchetypeHandlers.TryGetValue(entityId, out var handlers))
        {
            foreach (var handler in handlers)
            {
                handler.Invoke();
            }
        }
    }

    /// <summary>
    /// Removes the component from the entity.
    /// Note that this does not check if the entity has the component.
    /// </summary>
    public void RemoveComponent(Identifier entityId, Identifier componentId)
    {
        var oldArchetype = _entities[entityId].Archetype;
        var movedEntity = _entities[entityId].RemoveComponent(componentId);
        ProcessMovedEntity(movedEntity);
        if (_entityChangedArchetypeHandlers.TryGetValue(entityId, out var handlers))
        {
            foreach (var handler in handlers)
            {
                handler.Invoke();
            }
        }
    }

    /// <summary>
    /// Checks whether or not the entity has the given component.
    /// </summary>
    public bool HasComponent(Identifier entityId, Identifier componentId)
        => _entities[entityId].Archetype.HasComponent(componentId);

    /// <summary>
    /// Returns the value of the component.
    /// </summary>
    public T? GetComponent<T>(Identifier entityId, Identifier componentId)
        => _entities[entityId].GetValue<T>(componentId);

    /// <summary>
    /// Returns a reference to the value of the component.
    /// </summary>
    public ref T? GetRefComponent<T>(Identifier entityId, Identifier componentId)
        => ref _entities[entityId].GetValueRef<T>(componentId);

    /// <summary>
    /// Sets the value of the component.
    /// </summary>
    public void SetComponent<T>(Identifier entityId, Identifier componentId, T value)
        => _entities[entityId].SetValue(componentId, value);

    /// <summary>
    /// Copies the value for the <paramref name="componentId"/> from the <paramref name="sourceEntityId"/> into the <paramref name="entityId"/>.
    /// </summary>
    public void CopyValueFrom(Identifier entityId, Identifier sourceEntityId, Identifier componentId)
    {
        var entityEntry = _entities[entityId];
        var sourceEntityEntry = _entities[sourceEntityId];
        entityEntry.Archetype.GetComponentCollection(componentId).CopyValueFrom(sourceEntityEntry.Archetype.GetComponentCollection(componentId), sourceEntityEntry.Index, entityEntry.Index);
    }

    /// <summary>
    /// Returns all archetypes
    /// </summary>
    internal IEnumerable<Archetype> GetArchetypes() => _archetypes.Values;

    internal void AddEntityChangedArchetypeHandler(Identifier entityId, Action callback)
    {
        if (!_entityChangedArchetypeHandlers.TryGetValue(entityId, out var handlers))
        {
            handlers = [];
            _entityChangedArchetypeHandlers[entityId] = handlers;
        }

        handlers.Add(callback);
    }

    internal void RemoveEntityChangedArchetypeHandler(Identifier entityId, Action callback)
    {
        if (!_entityChangedArchetypeHandlers.TryGetValue(entityId, out var handlers))
        {
            return;
        }

        if (!handlers.Remove(callback))
        {
            return;
        }
    }

    /// <summary>
    /// Returns all existing archetypes that contain the 
    /// given component represented by <paramref name="componentId"/>
    /// </summary>
    internal ReadOnlySpan<Archetype> GetArchetypesContainingComponent(Identifier componentId)
        => _archetypes[componentId];

    /// <summary>
    /// Returns the archetype for the given <paramref name="entityId"/>
    /// </summary>
    internal Archetype? GetEntityArchetype(Identifier entityId)
        => _entities[entityId].Archetype;

    /// <summary>
    /// Returns the archetype entity entry for the given <paramref name="entityId"/>
    /// </summary>
    internal ArchetypeEntityEntry? GetArchetypeEntry(Identifier entityId)
    {
        var entry = _entities[entityId];
        return entry.Archetype is null ? null : entry;
    }

    private void ProcessMovedEntity(Option<MovedEntity> entity)
    {
        if (!entity.HasValue)
        {
            return;
        }

        var (entityToUpdate, entityNewIndex) = entity.Get();
        _entities[entityToUpdate].Index = entityNewIndex;
    }
}
