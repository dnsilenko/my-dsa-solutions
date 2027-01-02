public class Solution
{
    private int[] _cache;

    public int NumDecodings(string s)
    {
        _cache = new int[s.Length];
        Array.Fill(_cache, -1);

        return DFS(0, s);  
    }

    private int DFS(int i, string s)
    {
        if (i >= s.Length) return 1;
        if (s[i] == '0') return 0;
        if (_cache[i] != -1) return _cache[i];

        if (i + 1 < s.Length && ((s[i] == '2' && s[i + 1] <= '6') || (s[i] == '1' && s[i + 1] <= '9'))) 
        {
            _cache[i] = DFS(i + 1, s) + DFS(i + 2, s);
        }
        else
        {
            _cache[i] = DFS(i + 1, s);
        }
        
        return _cache[i];
    }
}
