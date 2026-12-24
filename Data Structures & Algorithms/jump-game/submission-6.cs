public class Solution
{
    public bool CanJump(int[] nums)
    {
        if (nums.Length == 1) return true;

        var canJumps = new bool[nums.Length];
        canJumps[0] = true;

        for (int i = 0; i < nums.Length; i++)
        {
            for (int j = i, c = 0; c < nums[i] && j < nums.Length - 1; j++, c++)
            {
                canJumps[j + 1] = true;
            }     
        }

        foreach (bool result in canJumps)
            if (result == false) return false;

        return true;
    }
}
