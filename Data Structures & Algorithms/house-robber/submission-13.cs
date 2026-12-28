public class Solution
{
    private int[] memo;

    public int Rob(int[] nums)
    {
        memo = new int[nums.Length]; // попередньо обчислені значення

        Array.Fill(memo, -1); // заповнюємо маркерами

        return Go(0, nums); 
    }

    private int Go(int i, int[] nums)
    {
        if (i >= nums.Length) return 0; 
        if (memo[i] != -1) return memo[i]; // якщо вже обчислювали це значення

        // щоб коректно пограбувати - грабуємо: поточний + через один або наступного
        memo[i] = Math.Max(nums[i] + Go(i + 2, nums), Go(i + 1, nums)); 
        return memo[i];
    }
}
