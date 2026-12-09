public class TrieNode
{
    public Dictionary<char, TrieNode> children = new();
    public bool end = false;
}

public class Solution
{
    public TrieNode root = new();
    public HashSet<string> result = new();
    bool[,] visited;

    public List<string> FindWords(char[][] board, string[] words)
    {
        BuildTrie(words);
        visited = new bool[board.Length, board[0].Length];

        for (int i = 0; i < board.Length; i++)
        {
            for (int j = 0; j < board[i].Length; j++)
            {
                SearchWord(i, j, board, root, new StringBuilder());
            }   
        }  

        return result.ToList();
    }

        private void SearchWord(int i, int j, char[][] board, TrieNode currentNode, StringBuilder sb)
        {
            if (i < 0 || i >= board.Length || j < 0 || j >= board[i].Length) return;
            if (visited[i, j] || !currentNode.children.ContainsKey(board[i][j])) return;

            visited[i, j] = true;
            currentNode = currentNode.children[board[i][j]];
            sb.Append(board[i][j]);

            if (currentNode.end) result.Add(sb.ToString());

            SearchWord(i + 1, j, board, currentNode, sb); SearchWord(i - 1, j, board, currentNode, sb);
            SearchWord(i, j + 1, board, currentNode, sb); SearchWord(i, j - 1, board, currentNode, sb);

            visited[i, j] = false;
            sb.Remove(sb.ToString().Length - 1, 1);
        }

    private void BuildTrie(string[] words)
    {
        foreach (string word in words)
        {
            var currentNode = root;

            foreach (char w in word)
            {
                if (!currentNode.children.ContainsKey(w)) currentNode.children[w] = new();
                currentNode = currentNode.children[w];
            }

            currentNode.end = true;
        }
    }
}
