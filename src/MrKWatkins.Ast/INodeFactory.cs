namespace MrKWatkins.Ast;

/// <summary>
/// Factory to create nodes for a tree.
/// </summary>
/// <typeparam name="TNode">The base type of nodes to create.</typeparam>
public interface INodeFactory<TNode>
    where TNode : Node<TNode>
{
    /// <summary>
    /// Creates a node of the specified type. The node must inherit from <typeparamref name="TNode" />.
    /// </summary>
    /// <param name="nodeType">The type of node to create.</param>
    /// <returns>The new node.</returns>
    /// <exception cref="ArgumentException"><paramref name="nodeType"/> is not a <typeparamref name="TNode"/>.</exception>
    [Pure]
    TNode Create(Type nodeType);
}