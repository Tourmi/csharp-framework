using System.Runtime.CompilerServices;

namespace Tourmi.EntityComponentSystem.Queries.Parameters;

/// <summary>
/// Query Parameter that contains a value to the component <typeparamref name="T"/>, 
/// without it being required.
/// </summary>
public readonly ref struct Optional<T>() : IQueryParam<Optional<T>>
{
    private readonly T? _value;
    private readonly bool _hasValue;

    /// <summary>
    /// Constructs an optional that has a value.
    /// </summary>
    public Optional(T value) : this()
    {
        _value = value;
        _hasValue = true;
    }

    /// <summary>
    /// Returns <see langword="true"/> if the parameter exists in the entity.
    /// </summary>
    [MemberNotNullWhen(true, nameof(ValueOrDefault))]
    public bool HasValue => _hasValue;

    /// <summary>
    /// Returns the optional param's value.
    /// </summary>
    public T Value => _hasValue ? _value! : throw new InvalidOperationException("Optional does not have a value.");

    /// <summary>
    /// Returns the value, or <see langword="default"/> if the optional param doesn't have a value.
    /// </summary>
    public T? ValueOrDefault => _value;

    static QueryParamGlobalCache IQueryParam<Optional<T>>.GetGlobalCache(World world)
    {
        var idCache = QueryParam.GetCache<StrongBox<Identifier>>();
        idCache.Value = world.GetEntityForType<T>().Id;
        return new(idCache);
    }

    static void IQueryParam<Optional<T>>.FreeGlobalCache(QueryParamGlobalCache existingCache, World world)
        => QueryParam.FreeCache(QueryParam.UnsafeCastCache<StrongBox<Identifier>>(existingCache));

    static QueryParamArchetypeCache IQueryParam<Optional<T>>.GetArchetypeCache(World world, Archetype archetype, QueryParamGlobalCache globalCache)
    {
        var componentId = QueryParam.UnsafeCastCache<StrongBox<Identifier>>(globalCache).Value;

        if (!QueryParam.HasComponent(world, archetype, componentId))
        {
            return new(null);
        }

        return new(QueryParam.GetComponentCollection<T>(world, archetype, componentId));
    }

    static void IQueryParam<Optional<T>>.FreeArchetypeCache(QueryParamArchetypeCache existingCache, QueryParamGlobalCache globalCache, World world, Archetype archetype)
        => QueryParam.FreeComponentCollection<T>(existingCache);

    static Optional<T> IQueryParam<Optional<T>>.CreateFrom(QueryParamEntityInfo entry)
    {
        // If the cache doesn't exist, then the component doesn't exist in the entity.
        if (entry.ArchetypeCache.Value is null)
        {
            return default;
        }

        var collection = QueryParam.UnsafeCastCache<IComponentCollection<T>>(entry.ArchetypeCache);
        return new(collection[entry.EntityIndex]!);
    }

    static void IQueryParam<Optional<T>>.UpdateFilter(EntityFilter filter) => filter.Allows<T>();
}
