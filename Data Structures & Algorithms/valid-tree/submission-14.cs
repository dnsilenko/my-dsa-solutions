public class Solution
{
    Dictionary<int, List<int>> graph = new();
    HashSet<int> visited = new(); 

    public bool ValidTree(int n, int[][] edges)
    {
        for (int i = 0; i < n; i++) graph[i] = new(); // ініціалізація графа
        foreach (var edge in edges) 
        {
            graph[edge[0]].Add(edge[1]);
            graph[edge[1]].Add(edge[0]);
        } 

        return GraphWithoutCycle(0, -1) && visited.Count == n;
    }

    private bool GraphWithoutCycle(int node, int prev)
    {          
        if (!graph.ContainsKey(node)) return true;
        if (visited.Contains(node)) return false;

        visited.Add(node);

        foreach (var neigh in graph[node])
        {
            if (neigh == prev) continue;
            if (!GraphWithoutCycle(neigh, node)) return false;
        }

        graph.Remove(node);
        return true;
    }
}
