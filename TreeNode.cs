using System;

namespace TreeTraversalsAndMetrics
{
    /// <summary>
    /// Represents a node in a binary tree.
    /// </summary>
    public class TreeNode
    {
        /// <summary>
        /// The integer value stored in this node.
        /// </summary>
        public int Value;

        /// <summary>
        /// Reference to the left child node.
        /// </summary>
        public TreeNode Left;

        /// <summary>
        /// Reference to the right child node.
        /// </summary>
        public TreeNode Right;

        /// <summary>
        /// Constructs a TreeNode with a given value.
        /// </summary>
        /// <param name="value">The integer value to store</param>
        public TreeNode(int value)
        {
            Value = value;
            Left = null;
            Right = null;
        }
    }
}

