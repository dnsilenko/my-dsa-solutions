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
    public bool IsSubtree(TreeNode root, TreeNode subRoot)
    {
        if (root is null) return false;

        if (IsTheSame(root, subRoot)) return true;

        return IsSubtree(root.left, subRoot) || IsSubtree(root.right, subRoot);
    }

    private bool IsTheSame(TreeNode root, TreeNode subRoot)
    {
        if (root is null && subRoot is null) return true;
        if (root is null || subRoot is null) return false;    

        if (root.val == subRoot.val) 
            return IsTheSame(root.left, subRoot.left) && IsTheSame(root.right, subRoot.right);

        return false; 
    }
}










