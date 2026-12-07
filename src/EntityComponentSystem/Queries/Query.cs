using System.Runtime.InteropServices;
using Tourmi.EntityComponentSystem.Queries.Parameters;
using static System.Diagnostics.CodeAnalysis.DynamicallyAccessedMemberTypes;

namespace Tourmi.EntityComponentSystem.Queries;

/// <summary>
/// Queries the <see cref="World"/> for entities filtered by the components of the <see cref="Query"/>.
/// </summary>
public sealed class Query : IDisposable
{
    private readonly World _world;
    private readonly EntityFilter _filter;
    private readonly List<Archetype> _cachedArchetypes = [];
    private readonly Dictionary<Identifier, int> _handlerCountPerEntity = [];

    private bool _isArchetypeCacheDirty = true;

    internal Query(World world, EntityFilter filter)
    {
        _world = world.ThrowIfNull();
        _filter = filter;

        _world.Archetypes.ArchetypeAdded += OnArchetypeAdded;
        _world.Archetypes.ArchetypeRemoved += OnArchetypeRemoved;
    }

    internal World World => _world;

    /// <summary>
    /// Generates a new query from the given query param <typeparamref name="T"/>
    /// </summary>
    public static Query FromQueryParam<T>(World world)
        where T : IQueryParam<T>, allows ref struct
    {
        var filter = new EntityFilter(world);
        T.UpdateFilter(filter);
        return new Query(world, filter);
    }

    /// <summary>
    /// Generates a new query from the given query param <typeparamref name="T"/>, 
    /// and parametrizing it with the given parameters.
    /// </summary>
    public static Query FromQueryParam<T>(World world, Identifier parameter1)
        where T : IQueryParam<T>, allows ref struct
    {
        var filter = new EntityFilter(world, parameter1);
        T.UpdateFilter(filter);
        return new Query(world, filter);
    }

    /// <summary>
    /// Generates a new query from the given query param <typeparamref name="T"/>
    /// </summary>
    public static Query FromDynamicParam<[DynamicallyAccessedMembers(Interfaces | PublicMethods | NonPublicMethods)] T>(World world)
        where T : allows ref struct
    {
        var callbacks = ParamCallbacks.For<T>();
        var filter = new EntityFilter(world);
        callbacks.UpdateFilter(filter);
        return new Query(world, filter);
    }

    /// <summary>
    /// Purges the cache for the query.
    /// </summary>
    public void PurgeCache()
    {
        _isArchetypeCacheDirty = true;
        ClearArchetypeCache();
        _filter.PurgeCache();
    }

    /// <summary>
    /// Disposes the query, freeing resources.
    /// </summary>
    public void Dispose()
    {
        ClearArchetypeCache();
        _world.Archetypes.ArchetypeAdded -= OnArchetypeAdded;
        _world.Archetypes.ArchetypeRemoved -= OnArchetypeRemoved;
    }

    /// <summary>
    /// Returns the query's matching archetypes
    /// </summary>
    internal ReadOnlySpan<Archetype> GetArchetypes() => CollectionsMarshal.AsSpan(GetArchetypesInternal());

    /// <summary>
    /// Returns all entity entries with their archetype that are targeted by the query.
    /// </summary>
    internal IEnumerable<ArchetypeEntityEntry> GetEntityEntries()
    {
        foreach (var archetype in GetArchetypesInternal())
        {
            for (var i = 0; i < archetype.EntityCount; i++)
            {
                yield return new(archetype, i);
            }
        }
    }

    /// <summary>
    /// Returns all entity Ids for the query. 
    /// Useful when general operations on the entity are needed.
    /// </summary>
    internal IEnumerable<Identifier> GetEntityIds()
    {
        foreach (var archetype in GetArchetypesInternal())
        {
            for (var i = 0; i < archetype.EntityCount; i++)
            {
                yield return archetype.Entities[i];
            }
        }
    }

    private List<Archetype> GetArchetypesInternal()
    {
        if (!_isArchetypeCacheDirty)
        {
            return _cachedArchetypes;
        }

        ClearArchetypeCache();
        _isArchetypeCacheDirty = false;

        foreach (var archetype in _world.Archetypes.GetArchetypes())
        {
            AddToCacheIfMatch(archetype);
        }

        return _cachedArchetypes;
    }

    private void OnArchetypeAdded(Archetype archetype) => AddToCacheIfMatch(archetype);

    private void OnArchetypeRemoved(Archetype archetype) => RemoveFromCache(archetype);

    private void AddToCacheIfMatch(Archetype archetype)
    {
        if (!_filter.ArchetypeMatches(archetype))
        {
            return;
        }

        _cachedArchetypes.Add(archetype);

        if (!_filter.CanHaveInheritedComponents())
        {
            return;
        }

        IncrementHandlerCountsRecursive(archetype);

        void IncrementHandlerCountsRecursive(Archetype archetype)
        {
            foreach (var component in archetype.Components)
            {
                if (!component.IsRelationId)
                {
                    continue;
                }

                var relationId = component.ToRelationId();

                if (relationId.BuiltInRelationTypeOrNull is not BuiltInRelationType.IsA)
                {
                    continue;
                }

                var targetId = _world.GetRelationTarget(relationId);
                if (targetId == default)
                {
                    continue;
                }

                var handlerCount = _handlerCountPerEntity.GetValueOrDefault(targetId);
                handlerCount += 1;

                if (handlerCount is 1)
                {
                    _world.Archetypes.AddEntityChangedArchetypeHandler(targetId, OnEntityChangedArchetype);
                }

                _handlerCountPerEntity[targetId] = handlerCount;

                var superArchetype = _world.Archetypes.GetEntityArchetype(targetId);
                if (superArchetype is not null)
                {
                    IncrementHandlerCountsRecursive(superArchetype);
                }
            }
        }
    }

    private void RemoveFromCache(Archetype archetype)
    {
        if (!_cachedArchetypes.Remove(archetype))
        {
            return;
        }

        if (!_filter.CanHaveInheritedComponents())
        {
            return;
        }

        DecrementHandlerCountsRecursive(archetype);

        void DecrementHandlerCountsRecursive(Archetype archetype)
        {
            foreach (var component in archetype.Components)
            {
                if (!component.IsRelationId)
                {
                    continue;
                }

                var relationId = component.ToRelationId();

                if (relationId.BuiltInRelationTypeOrNull is not BuiltInRelationType.IsA)
                {
                    continue;
                }

                var targetId = _world.GetRelationTarget(relationId);
                if (targetId == default)
                {
                    continue;
                }

                if (!_handlerCountPerEntity.TryGetValue(targetId, out var handlerCount))
                {
                    continue;
                }

                handlerCount -= 1;
                if (handlerCount > 0)
                {
                    _handlerCountPerEntity[targetId] = handlerCount;
                }
                else
                {
                    _handlerCountPerEntity.Remove(targetId);
                    _world.Archetypes.RemoveEntityChangedArchetypeHandler(targetId, OnEntityChangedArchetype);
                }

                var superArchetype = _world.Archetypes.GetEntityArchetype(targetId);
                if (superArchetype is not null)
                {
                    DecrementHandlerCountsRecursive(superArchetype);
                }
            }
        }
    }

    private void ClearArchetypeCache()
    {
        foreach (var (id, count) in _handlerCountPerEntity)
        {
            if (count > 0)
            {
                _world.Archetypes.RemoveEntityChangedArchetypeHandler(id, OnEntityChangedArchetype);
            }
        }

        _cachedArchetypes.Clear();
        _handlerCountPerEntity.Clear();
        _isArchetypeCacheDirty = true;
    }

    private void OnEntityChangedArchetype() => ClearArchetypeCache();
}
