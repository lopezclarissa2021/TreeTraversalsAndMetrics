using System;
using System.Collections.Generic;

namespace TreeTraversalsAndMetrics
{
    public static class TreeAlgorithms
    {
        /// <summary>
        /// Performs an inorder traversal (Left, Root, Right).
        /// </summary>
        /// <param name="node">Current node</param>
        /// <param name="output">List to collect node values</param>
        /// <remarks>Time: O(n), Space: O(n)</remarks>
        public static void Inorder(TreeNode node, List<int> output)
        {
            if (node == null) return;
            Inorder(node.Left, output);
            output.Add(node.Value);
            Inorder(node.Right, output);
        }

        /// <summary>
        /// Performs a preorder traversal (Root, Left, Right).
        /// </summary>
        /// <param name="node">Current node</param>
        /// <param name="output">List to collect node values</param>
        /// <remarks>Time: O(n), Space: O(n)</remarks>
        public static void Preorder(TreeNode node, List<int> output)
        {
            if (node == null) return;
            output.Add(node.Value);
            Preorder(node.Left, output);
            Preorder(node.Right, output);
        }

        /// <summary>
        /// Performs a postorder traversal (Left, Right, Root).
        /// </summary>
        /// <param name="node">Current node</param>
        /// <param name="output">List to collect node values</param>
        /// <remarks>Time: O(n), Space: O(n)</remarks>
        public static void Postorder(TreeNode node, List<int> output)
        {
            if (node == null) return;
            Postorder(node.Left, output);
            Postorder(node.Right, output);
            output.Add(node.Value);
        }

        /// <summary>
        /// Calculates the height of the tree in edges.
        /// </summary>
        /// <param name="node">Root node</param>
        /// <returns>Height in edges</returns>
        /// <remarks>Time: O(n), Space: O(n)</remarks>
        public static int Height(TreeNode node)
        {
            if (node == null) return -1;
            return 1 + Math.Max(Height(node.Left), Height(node.Right));
        }

        /// <summary>
        /// Calculates the depth of a target node from the root.
        /// </summary>
        /// <param name="root">Root node</param>
        /// <param name="target">Target value</param>
        /// <returns>Depth in edges, or -1 if not found</returns>
        /// <remarks>Time: O(h), Space: O(h)</remarks>
        public static int Depth(TreeNode root, int target)
        {
            if (root == null) return -1;
            if (root.Value == target) return 0;

            int left = Depth(root.Left, target);
            if (left != -1) return left + 1;

            int right = Depth(root.Right, target);
            if (right != -1) return right + 1;

            return -1;
        }
    }
}
