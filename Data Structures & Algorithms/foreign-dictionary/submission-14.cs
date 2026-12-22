public class Solution
{
    Dictionary<char, HashSet<char>> dictionary = new(); // символ : наступні після нього (у словнику)
    HashSet<char> visited = new(); // відвідувані символи (задля виявлення зацикленності)

    public string foreignDictionary(string[] words)
    {
        for (int i = 0; i < words.Length; i++)
            for (int j = 0; j < words[i].Length; j++)
                if (!dictionary.ContainsKey(words[i][j])) dictionary[words[i][j]] = new();

        for (int i = 1; i < words.Length; i++)
        {   
            if (words[i - 1] == words[i]) continue; // однакові слова не дають інформації
            if (words[i - 1].Contains(words[i])) return string.Empty; // умова
            
            int minLength = Math.Min(words[i].Length, words[i - 1].Length); // довжина меншого слова

            for (int j = 0; j < minLength; j++)
            {
                if (words[i - 1][j] == words[i][j]) continue; // однакові символи не дають інформації
                dictionary[words[i - 1][j]].Add(words[i][j]); break; // додаємо перший різний символ
            }
        }    

        StringBuilder sb1 = new(); StringBuilder sb2 = new();

        for (int i = 0; i < words.Length; i++)
        {
            for (int j = 0; j < words[i].Length; j++)
            {
                string part = BuildString(words[i][j], new StringBuilder());
                if (part is null) return string.Empty; // якщо виявили зацикленність

                sb1.Append(part);
            }
        } // після чого там реверс (бо DFS йде у кінець і StringBuilder будується із кінця)

        string result = sb1.ToString();
        for (int i = result.Length - 1; i >= 0; i--)  
            sb2.Append(result[i]);

        return sb2.ToString();
    }

    private string BuildString(char ch, StringBuilder sb)
    {
        if (!dictionary.ContainsKey(ch)) return string.Empty; // результат із цього символа уже брали 
        if (visited.Contains(ch)) return null; // виявили зацикленність
        visited.Add(ch);

        foreach (char c in dictionary[ch]) // проходимось усіма наступними символами
        {
            string result = BuildString(c, sb);
            if (result is null) return null; // якщо виявили зацикленність
        }

        sb.Append(ch);
        dictionary.Remove(ch); // зацикленність із цього символа не виявлено (щоб сюди вже не ходити)

        return sb.ToString();
    }
}