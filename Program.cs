using System;
using System.Collections.Generic;
using TreeTraversalsAndMetrics;

namespace TreeTraversalsAndMetrics
{
    class Program
    {
        static void Main(string[] args)
        {
            // 🌳 Build the teaching tree
            TreeNode root = new TreeNode(38);
            root.Left = new TreeNode(27);
            root.Right = new TreeNode(43);
            root.Left.Left = new TreeNode(3);
            root.Left.Right = new TreeNode(9);

            // 📋 Traversal outputs
            var inorder = new List<int>();
            var preorder = new List<int>();
            var postorder = new List<int>();

            TreeAlgorithms.Inorder(root, inorder);
            TreeAlgorithms.Preorder(root, preorder);
            TreeAlgorithms.Postorder(root, postorder);

            Console.WriteLine("Inorder: " + string.Join(", ", inorder));     // Expected: 3, 27, 9, 38, 43
            Console.WriteLine("Preorder: " + string.Join(", ", preorder));   // Expected: 38, 27, 3, 9, 43
            Console.WriteLine("Postorder: " + string.Join(", ", postorder)); // Expected: 3, 9, 27, 43, 38

            // 📏 Height
            Console.WriteLine("\nHeight of tree: " + TreeAlgorithms.Height(root)); // Expected: 2

            // 📐 Depths
            int[] targets = { 38, 27, 43, 3, 9 };
            foreach (int target in targets)
            {
                int depth = TreeAlgorithms.Depth(root, target);
                Console.WriteLine($"Depth of {target}: {depth}");
            }
        }
    }
}

