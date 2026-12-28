public class Solution
{
    public int Rob(int[] nums)
    {
        if (nums.Length == 1) return nums[0];

        var memo1 = new int[nums.Length];
        var memo2 = new int[nums.Length];

        Array.Fill(memo1, -1);
        Array.Fill(memo2, -1);

        Go(0, nums, memo1, true);
        Go(1, nums, memo2, false);

        return Math.Max(memo1[0], memo2[1]);
    }

    private int Go(int i, int[] nums, int[] memo, bool first)
    {
        if (i >= nums.Length || (first && i == nums.Length - 1)) return 0;
        if (memo[i] != -1) return memo[i];

        memo[i] = Math.Max(nums[i] + Go(i + 2, nums, memo, first), Go(i + 1, nums, memo, first));
        return memo[i];
    }
}
