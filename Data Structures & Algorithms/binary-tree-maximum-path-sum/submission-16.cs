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
    int result = int.MinValue;

    public int MaxPathSum(TreeNode root)
    {
        DFS(root);
        return result;
    }

    private int DFS(TreeNode root)
    {
        if (root is null) return 0;

        int left = Math.Max(DFS(root.left), 0);
        int right = Math.Max(DFS(root.right), 0);

        int max = Math.Max(
            Math.Max(left, right) + root.val,
            left + right + root.val);

        result = Math.Max(max, result);
        return Math.Max(left, right) + root.val;
    }
}














