public class Solution
{
    private int[] memo;

    public int ClimbStairs(int n)
    {     
        memo = new int[n + 1];  
        
        Array.Fill(memo, -1);
        memo[n] = 1;

        return Go(0, n);
    }

    private int Go(int i, int n)
    {
        if (i > n) return 0;
        if (memo[i] != -1) return memo[i];

        memo[i] = Go(i + 1, n) + Go(i + 2, n);
        return memo[i];
    }
}
