public class TrieNode
{
    public Dictionary<char, TrieNode> children = new();
    public bool end = false;

    public bool Search(string word)
    {
        var currentNode = this;

        for (int i = 0; i < word.Length; i++)
        {
            if (word[i] == '.') 
            {
                if (i == word.Length - 1) 
                {
                    foreach (var child in currentNode.children.Values)
                    {
                        if (child.end) return true;
                    }  

                    return false;
                }

                foreach (var child in currentNode.children.Values)
                {
                    if (child.Search(word.Substring(i + 1))) return true;
                }

                return false;
            }

            if (!currentNode.children.ContainsKey(word[i])) return false;

            currentNode = currentNode.children[word[i]];
        }

        return currentNode.end;    
    }
}

public class WordDictionary
{
    public TrieNode root = new();
    
    public void AddWord(string word)
    {
        var currentNode = root;

        foreach (char w in word)
        {
            if (!currentNode.children.ContainsKey(w)) currentNode.children[w] = new();

            currentNode = currentNode.children[w];
        }

        currentNode.end = true;
    }
    
    public bool Search(string word)
    {
        var currentNode = root;

        for (int i = 0; i < word.Length; i++)
        {
            if (word[i] == '.') 
            {
                foreach (var child in currentNode.children.Values)
                {
                    if (child.Search(word.Substring(i + 1))) return true;
                }

                return false;
            }
            else
            {
                if (!currentNode.children.ContainsKey(word[i])) return false;

                currentNode = currentNode.children[word[i]];
            }
        }  

        return currentNode.end;       
    }
}
