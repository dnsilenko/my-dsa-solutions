public class Solution
{
    private int[] memo;

    public int Rob(int[] nums)
    {
        memo = new int[nums.Length];

        Array.Fill(memo, -1);
        memo[nums.Length - 1] = nums[nums.Length - 1];

        return Go(0, nums); 
    }

    private int Go(int i, int[] nums)
    {
        if (i >= nums.Length) return 0;
        if (memo[i] != -1) return memo[i];

        memo[i] = Math.Max(nums[i] + Go(i + 2, nums), Go(i + 1, nums)); 
        return memo[i];
    }
}
