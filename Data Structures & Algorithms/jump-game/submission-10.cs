public class Solution
{
    public bool CanJump(int[] nums)
    {
        int lastIndex = 0; // куди найдалі можна зайти (індекс)
        for (int i = 0; i < nums.Length; i++) 
        {
            // до поточного індекса дійти не можна
            if (lastIndex < i) break; 

            // куди найдалі можна зайти із поточного індекса
            lastIndex = Math.Max(lastIndex, i + nums[i]);
        }

        return lastIndex >= nums.Length - 1;
    }
}
