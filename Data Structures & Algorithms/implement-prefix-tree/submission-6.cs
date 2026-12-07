public class TrieNode
{
    public Dictionary<char, TrieNode> children = new();    
    public bool end = false;
}

public class PrefixTree
{
    public TrieNode root;

    public PrefixTree() { root = new(); }
    
    public void Insert(string word)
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

        foreach (char w in word)
        {
            if (!currentNode.children.ContainsKey(w)) return false;

            currentNode = currentNode.children[w];
        }    

        return currentNode.end;
    }
    
    public bool StartsWith(string prefix)
    {
        var currentNode = root;       

        foreach (char p in prefix)
        {
            if (!currentNode.children.ContainsKey(p)) return false;

            currentNode = currentNode.children[p];
        }    

        return true;  
    }
}
