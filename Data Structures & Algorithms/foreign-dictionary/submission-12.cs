public class Solution
{
    Dictionary<char, HashSet<char>> dictionary = new(); // символ : наступні після нього (у словнику)
    HashSet<char> visited = new();

    public string foreignDictionary(string[] words)
    {
        for (int i = 0; i < words.Length; i++)
            for (int j = 0; j < words[i].Length; j++)
                if (!dictionary.ContainsKey(words[i][j])) dictionary[words[i][j]] = new();

        for (int i = 1; i < words.Length; i++)
        {   
            if (words[i - 1] == words[i]) continue;
            if (words[i - 1].Contains(words[i])) return string.Empty;
            
            int minLength = Math.Min(words[i].Length, words[i - 1].Length);

            for (int j = 0; j < minLength; j++)
            {
                if (words[i - 1][j] == words[i][j]) continue;

                dictionary[words[i - 1][j]].Add(words[i][j]);
                break;
            }
        }    

        StringBuilder sb1 = new();
        StringBuilder sb2 = new();

        for (int i = 0; i < words.Length; i++)
        {
            for (int j = 0; j < words[i].Length; j++)
            {
                string part = BuildString(words[i][j], new StringBuilder());
                if (part is null) return string.Empty; 

                sb1.Append(part);
            }
        }

        string result = sb1.ToString();
        for (int i = result.Length - 1; i >= 0; i--) sb2.Append(result[i]);
        return sb2.ToString();
    }

    private string BuildString(char ch, StringBuilder sb)
    {
        if (!dictionary.ContainsKey(ch)) return string.Empty;
        if (visited.Contains(ch)) return null;
        visited.Add(ch);

        foreach (char c in dictionary[ch])
        {
            string result = BuildString(c, sb);
            if (result is null) return null;
        }

        sb.Append(ch);
        dictionary.Remove(ch);

        return sb.ToString();
    }
}