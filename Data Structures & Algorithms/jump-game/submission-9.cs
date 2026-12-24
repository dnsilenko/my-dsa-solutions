public class Solution
{
    public bool CanJump(int[] nums)
    {
        int lastIndex = 0;
        for (int i = 0; i < nums.Length; i++)
        {
            if (lastIndex < i) break;

            lastIndex = Math.Max(lastIndex, i + nums[i]);
        }

        return lastIndex >= nums.Length - 1;
    }
}
