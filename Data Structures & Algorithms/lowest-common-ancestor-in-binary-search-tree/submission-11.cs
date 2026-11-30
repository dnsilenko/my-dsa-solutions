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
    public TreeNode LowestCommonAncestor(TreeNode root, TreeNode p, TreeNode q)
    {
        int l = Math.Min(p.val, q.val);
        int r = Math.Max(p.val, q.val);

        return DFS(root, l, r);
    }

    private TreeNode DFS(TreeNode root, int l, int r)
    {
        if (root.val >= l && root.val <= r) return root;
        if (root.val == l || root.val == r) return root;

        if (root.val < l) return DFS(root.right, l, r);
        else return DFS(root.left, l, r);
    }
}














