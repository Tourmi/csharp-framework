namespace Tourmi.EntityComponentSystem.Queries.Parameters;

/// <summary>
/// Allows entities that have the component <typeparamref name="T"/> to be included in the query.
/// Useful when a query should also return entities with <see cref="Disabled"/>, <see cref="Prefab"/>, 
/// or any other components marked with <see cref="ExcludedFromQueries"/>.
/// </summary>
public readonly ref struct Allow<T>() : IQueryParam<Allow<T>>
{
    static Allow<T> IQueryParam<Allow<T>>.CreateFrom(QueryParamEntityInfo entry) => default;

    static void IQueryParam<Allow<T>>.UpdateFilter(EntityFilter filter) => filter.Allows<T>();
}
