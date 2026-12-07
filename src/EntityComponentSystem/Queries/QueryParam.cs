using System.Runtime.CompilerServices;

namespace Tourmi.EntityComponentSystem.Queries;

/// <summary>
/// Provides utility methods for constructing query parameters.
/// </summary>
internal static class QueryParam
{
    /// <summary>
    /// Returns a cached static instance of <typeparamref name="T"/>
    /// </summary>
    internal static T GetCache<T>()
        where T : class, new()
    {
        var pool = ThreadStaticProvider<Pool<T>>.Value;
        if (!pool.TryPop(out var cache))
        {
            cache = new();
        }

        return cache;
    }

    /// <summary>
    /// Casts the given <paramref name="cache"/> to the given type <typeparamref name="T"/>.
    /// </summary>
    /// <remarks>
    /// This function does an unsafe cast for better performance.
    /// </remarks>
    internal static T UnsafeCastCache<T>(QueryParamGlobalCache cache)
        where T : class
    {
        Debug.Assert(cache.Value is T, "Cache didn't have expected type.");
        return Unsafe.As<T>(cache.Value);
    }

    /// <inheritdoc cref="UnsafeCastCache{T}(QueryParamGlobalCache)"/>
    internal static T UnsafeCastCache<T>(QueryParamArchetypeCache cache)
        where T : class
    {
        Debug.Assert(cache.Value is T, "Cache didn't have expected type.");
        return Unsafe.As<T>(cache.Value);
    }

    /// <summary>
    /// Frees the cached instance returned by <see cref="GetCache"/>.
    /// Make sure this is always called once the cache is no longer needed,
    /// to avoid garbage collection.
    /// </summary>
    internal static void FreeCache<T>(T cache)
        where T : class, new()
    {
        var pool = ThreadStaticProvider<Pool<T>>.Value;
        pool.Push(cache);
    }

    internal static bool HasComponent(World world, Archetype archetype, Identifier componentId)
    {
        if (archetype.HasComponent(componentId))
        {
            return true;
        }

        return GetSuperEntityArchetypeEntryForComponent(world, archetype, componentId) is not null;
    }

    internal static IComponentCollection<T> GetComponentCollection<T>(World world, Archetype archetype, Identifier componentId)
    {
        if (archetype.HasComponent(componentId))
        {
            return archetype.GetComponentCollection<T>(componentId);
        }

        var superEntityEntry = GetSuperEntityArchetypeEntryForComponent(world, archetype, componentId);
        var singleValueCollection = GetCache<SingleValueComponentCollection<T>>();
        singleValueCollection[0] = superEntityEntry is null ? default : superEntityEntry.Value.GetValue<T>(componentId) ?? default;
        return singleValueCollection;
    }

    internal static void FreeComponentCollection<T>(QueryParamArchetypeCache cacheEntry)
    {
        if (cacheEntry.Value is not SingleValueComponentCollection<T> singleValueCollection)
        {
            return;
        }

        singleValueCollection[0] = default;
        FreeCache(singleValueCollection);
    }

    private static ArchetypeEntityEntry? GetSuperEntityArchetypeEntryForComponent(World world, Archetype archetype, Identifier componentId)
    {
        if (!world.Has(componentId, FixedIds.Events.OnExtendInherit))
        {
            return default;
        }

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

            var targetId = world.GetRelationTarget(relationId);
            var superArchetypeEntry = world.Archetypes.GetArchetypeEntry(targetId);
            if (superArchetypeEntry is null)
            {
                continue;
            }

            if (superArchetypeEntry.Value.Archetype.HasComponent(componentId))
            {
                return superArchetypeEntry;
            }

            var superResult = GetSuperEntityArchetypeEntryForComponent(world, superArchetypeEntry.Value.Archetype, componentId);
            if (superResult is not null)
            {
                return superResult;
            }
        }

        return default;
    }
}
