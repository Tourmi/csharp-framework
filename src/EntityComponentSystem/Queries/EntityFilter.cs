using Tourmi.EntityComponentSystem.Queries.Parameters;

namespace Tourmi.EntityComponentSystem.Queries;

/// <summary>
/// Contains information that queries use to filter out entities.
/// </summary>
public sealed class EntityFilter
{
    private readonly World _world;
    private readonly Identifier[] _parameters = new Identifier[8];

    private readonly HashSet<Identifier> _requiredComponentIds = [];
    private readonly HashSet<Identifier> _excludedComponentIds = [];
    private readonly HashSet<Identifier> _defaultExcludedComponentIds = [];

    internal EntityFilter(World world, bool shouldFetchDefaultExcludedComponents = true)
    {
        _world = world;

        if (shouldFetchDefaultExcludedComponents)
        {
            _world.GetCachedQueryFor<With<ExcludedFromQueries>>().ForEach((Identifier id) =>
            {
                _ = _defaultExcludedComponentIds.Add(id);
            });
        }
    }

    internal EntityFilter(World world, Identifier parameter1) : this(world)
    {
        _parameters[0] = parameter1;
    }

    /// <summary>
    /// Specifies that a component of type <typeparamref name="T"/> is required.
    /// </summary>
    public void Requires<T>() => Requires(_world.GetEntityForType<T>());

    /// <summary>
    /// Specifies that a component with the given <paramref name="componentId"/> is required.
    /// </summary>
    public void Requires(Identifier componentId)
    {
        var id = GetParametrizedComponentId(componentId);
        _ = _requiredComponentIds.Add(id);
        _ = _defaultExcludedComponentIds.Remove(id);
    }

    /// <summary>
    /// Allows components of type <typeparamref name="T"/> to be included in the query.
    /// Only useful for components marked with <see cref="ExcludedFromQueries"/>, such as <see cref="Prefab"/> or <see cref="Disabled"/>.
    /// </summary>
    public void Allows<T>() => Allows(_world.GetEntityForType<T>());

    /// <summary>
    /// Allows components with the id <paramref name="componentId"/> to be included in the query.
    /// Only useful for components marked with <see cref="ExcludedFromQueries"/>, such as <see cref="Prefab"/> or <see cref="Disabled"/>.
    /// </summary>
    public void Allows(Identifier componentId)
    {
        var id = GetParametrizedComponentId(componentId);

        if (id == FixedIds.Relations.Wildcard)
        {
            _defaultExcludedComponentIds.Clear();
        }
        else
        {
            _ = _defaultExcludedComponentIds.Remove(id);
        }
    }

    /// <summary>
    /// Specifies that entities with the component <typeparamref name="T"/> should be excluded.
    /// </summary>
    public void Excludes<T>() => Excludes(_world.GetEntityForType<T>());

    /// <summary>
    /// Specifies that entities with the component represented by the given <paramref name="componentId"/> should be excluded.
    /// </summary>
    public void Excludes(Identifier componentId)
    {
        var id = GetParametrizedComponentId(componentId);
        _ = _excludedComponentIds.Add(id);
        _ = _defaultExcludedComponentIds.Remove(id);
    }

    /// <summary>
    /// Returns <see langword="true"/> if the given <paramref name="archetype"/> passes this filter.
    /// </summary>
    internal bool ArchetypeMatches(Archetype archetype)
    {
        _ = archetype.ThrowIfNull();

        foreach (var componentId in archetype.Components)
        {
            foreach (var excludedComponent in _excludedComponentIds)
            {
                if (RelationsMatch(componentId, excludedComponent))
                {
                    return false;
                }
            }

            foreach (var excludedComponent in _defaultExcludedComponentIds)
            {
                if (RelationsMatch(componentId, excludedComponent))
                {
                    return false;
                }
            }
        }

        foreach (var requiredComponentId in _requiredComponentIds)
        {
            var hasComponent = false;

            foreach (var componentId in archetype.Components)
            {
                if (RelationsMatch(componentId, requiredComponentId))
                {
                    hasComponent = true;
                    break;
                }
            }

            if (!hasComponent)
            {
                return false;
            }
        }

        return true;
    }

    private Identifier GetParametrizedComponentId(Identifier id)
    {
        if (id.IsRelationId)
        {
            var relationId = id.ToRelationId();
            if (TryParametrizeId(relationId.Target, out var newTarget))
            {
                return relationId.WithTarget(newTarget.ShortId);
            }

            return id;
        }

        if (TryParametrizeId(id, out var parametrizedId))
        {
            return parametrizedId;
        }

        return id;
    }

    private bool TryParametrizeId(Identifier id, out Identifier parametrizedId)
    {
        if (id >= FixedIds.Special.Parameter1 && id <= FixedIds.Special.Parameter8)
        {
            parametrizedId = _parameters[id.ShortId - FixedIds.Special.Parameter1.ShortId];
            return true;
        }

        parametrizedId = id;
        return false;
    }

    private bool RelationsMatch(Identifier component, Identifier componentToMatch)
    {
        if (component == componentToMatch)
        {
            return true;
        }

        if (!component.IsRelationId || !componentToMatch.IsRelationId)
        {
            return false;
        }

        var relation = component.ToRelationId();
        var relationToMatch = componentToMatch.ToRelationId();

        if (relationToMatch.Target == FixedIds.Relations.Wildcard.ShortId)
        {
            if (relationToMatch.BuiltInRelationTypeOrNull is BuiltInRelationType.Wildcard)
            {
                return true;
            }

            if (relationToMatch.RelationType == relation.RelationType)
            {
                return true;
            }
        }
        else if (relationToMatch.BuiltInRelationTypeOrNull is BuiltInRelationType.Wildcard)
        {
            if (relation.Target == relationToMatch.Target)
            {
                return true;
            }
        }

        if (relation.RelationType == relationToMatch.RelationType)
        {
            var relationDefinition = _world.GetRelationDefinition(relation.RelationType);
            if (relationDefinition.Has<Transitive>() && _world.TransitiveRelationsMatch(relation, relationToMatch))
            {
                return true;
            }
        }

        return false;
    }
}
