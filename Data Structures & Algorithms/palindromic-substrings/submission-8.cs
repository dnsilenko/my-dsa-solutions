public class Solution
{
    public int CountSubstrings(string s)
    {
        int counter = 0;
        for (int i = 0; i < s.Length; i++)
        {
            for (int l = i, r = i; l >= 0 && r < s.Length; l--, r++)
            {
                if (s[l] == s[r]) counter++;
                else break;
            }    

            for (int l = i, r = i + 1; l >= 0 && r < s.Length; l--, r++)
            {
                if (s[l] == s[r]) counter++;
                else break;
            }  
        }    

        return counter;
    }
}
