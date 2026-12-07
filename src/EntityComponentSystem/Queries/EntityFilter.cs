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
    private readonly HashSet<Identifier> _specifiedComponentIds = [];
    private readonly HashSet<Identifier> _defaultExcludedComponentIds = [];
    private readonly HashSet<Identifier> _inheritableComponents = [];
    private readonly bool _hasDefaultExcludedComponents;

    private bool _shouldFetchDefaultExcludedComponents;
    private bool _canHaveInheritedComponents;

    internal EntityFilter(World world, bool hasDefaultExcludedComponents = true)
    {
        _world = world;
        _shouldFetchDefaultExcludedComponents = _hasDefaultExcludedComponents = hasDefaultExcludedComponents;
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
        _ = _specifiedComponentIds.Add(id);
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
        _ = _specifiedComponentIds.Add(id);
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
        _ = _specifiedComponentIds.Add(id);
    }

    /// <summary>
    /// Purges the filter's cache.
    /// </summary>
    public void PurgeCache() => _shouldFetchDefaultExcludedComponents = _hasDefaultExcludedComponents;

    /// <summary>
    /// Returns <see langword="true"/> if the filter's component list has any components that can be inherited.
    /// </summary>
    internal bool CanHaveInheritedComponents()
    {
        InitializeCache();

        return _canHaveInheritedComponents;
    }

    /// <summary>
    /// Returns <see langword="true"/> if the given <paramref name="archetype"/> passes this filter.
    /// </summary>
    internal bool ArchetypeMatches(Archetype archetype)
    {
        _ = archetype.ThrowIfNull();

        InitializeCache();

        return
            AllComponentsMatchExpectedResult(archetype, _excludedComponentIds, expectedResult: false) &&
            AllComponentsMatchExpectedResult(archetype, _defaultExcludedComponentIds, expectedResult: false) &&
            AllComponentsMatchExpectedResult(archetype, _requiredComponentIds, expectedResult: true);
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

    private bool AllComponentsMatchExpectedResult(Archetype archetype, HashSet<Identifier> componentsToMatch, bool expectedResult)
    {
        foreach (var componentToMatch in componentsToMatch)
        {
            var result = ComponentMatchesExpectedResult(archetype, componentToMatch, expectedResult, _inheritableComponents.Contains(componentToMatch));

            /* result,  expected,   action
             * true,    true,       continue
             * false,   true,       return false early
             * true,    false,      continue
             * false,   false,      return false early
             */
            if (!result)
            {
                return false;
            }
        }

        return true;
    }

    private bool ComponentMatchesExpectedResult(Archetype archetype, Identifier componentToMatch, bool expectedResult, bool recursive)
    {
        foreach (var componentId in archetype.Components)
        {
            if (ComponentMatches(componentId, componentToMatch))
            {
                return expectedResult;
            }
        }

        if (!recursive)
        {
            return !expectedResult;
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

            var superEntityId = _world.GetRelationTarget(relationId);
            var superArchetype = _world.Archetypes.GetEntityArchetype(superEntityId);
            if (superArchetype is null)
            {
                continue;
            }

            var result = ComponentMatchesExpectedResult(superArchetype, componentToMatch, expectedResult, true);

            /* result,  expected,   action
             * true,    true,       return true early
             * false,   true,       continue
             * true,    false,      continue
             * false,   false,      return false early
             */
            if (result == expectedResult)
            {
                return expectedResult;
            }
        }

        return !expectedResult;
    }

    private bool ComponentMatches(Identifier component, Identifier componentToMatch)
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

    private void InitializeCache()
    {
        if (!_shouldFetchDefaultExcludedComponents)
        {
            return;
        }

        _shouldFetchDefaultExcludedComponents = false;
        _defaultExcludedComponentIds.Clear();
        _inheritableComponents.Clear();

        var query = _world.GetCachedQueryFor<With<ExcludedFromQueries>>();

        // Bad, since it should only be purged if entities having the
        // ExcludedFromQueries component changed, but works for now
        // TODO: Fix this
        query.PurgeCache();

        query.ForEach((Identifier id) =>
        {
            if (!_specifiedComponentIds.Contains(id))
            {
                _ = _defaultExcludedComponentIds.Add(id);
            }
        });

        LoadInheritableComponents(_requiredComponentIds);
        LoadInheritableComponents(_excludedComponentIds);
        LoadInheritableComponents(_defaultExcludedComponentIds);
        _canHaveInheritedComponents = _inheritableComponents.Count > 0;
    }

    private void LoadInheritableComponents(HashSet<Identifier> sourceCollection)
    {
        foreach (var id in sourceCollection)
        {
            var definitionId = id;
            if (id.IsRelationId)
            {
                var relationId = id.ToRelationId();
                if (relationId.BuiltInRelationTypeOrNull is BuiltInRelationType.Wildcard)
                {
                    _inheritableComponents.Add(id);
                    continue;
                }

                definitionId = _world.GetRelationDefinition(relationId.RelationType);
            }

            if (!_world.Has(definitionId, FixedIds.Events.OnExtendInherit))
            {
                continue;
            }

            _inheritableComponents.Add(id);
        }
    }
}
