/**
 * Definition for a binary tree node.
 * public class TreeNode {
 *     public int val;
 *     public TreeNode left;
 *     public TreeNode right;
 *     public TreeNode(int val=0, TreeNode left=null, TreeNode right=null) {
 *         this.val = val;
 *         this.left = left;
 *         this.right = right;
 *     }
 * }
 */

public class Solution
{
    public TreeNode InvertTree(TreeNode root)
    {
        return DFS(root);
    }

    private TreeNode DFS(TreeNode root)
    {
        if (root is null) return root;

        var left = DFS(root.left);
        var right = DFS(root.right);

        root.left = right;
        root.right = left;

        return root;
    }
}






















