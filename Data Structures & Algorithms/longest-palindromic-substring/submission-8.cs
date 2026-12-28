public class Solution
{
    public string LongestPalindrome(string s)
    {
        int start = 0, end = 0;

        for (int i = 0; i < s.Length; i++)   
        {
            for (int l = i, r = i; l >= 0 && r < s.Length; l--, r++)
            {
                if (s[l] != s[r]) break;

                if (r - l > end - start)
                {
                    start = l;
                    end = r;
                }
            } 

            for (int l = i, r = i + 1; l >= 0 && r < s.Length; l--, r++)
            {
                if (s[l] != s[r]) break;

                if (r - l > end - start)
                {
                    start = l;
                    end = r;
                }
            } 
        }

        return s.Substring(start, end - start + 1);
    }
}
