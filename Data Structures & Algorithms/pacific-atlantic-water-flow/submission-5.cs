public class Solution
{
    HashSet<(int i, int j)> pacific = new();
    HashSet<(int i, int j)> atlantic = new();

    public List<List<int>> PacificAtlantic(int[][] heights)
    {
        List<List<int>> result = new();

        for (int i = 0; i < heights.Length; i++) 
            DFS(i, 0, int.MinValue, pacific, heights);
        for (int j = 0; j < heights[0].Length; j++) 
            DFS(0, j, int.MinValue, pacific, heights); 

        for (int i = 0; i < heights.Length; i++) 
            DFS(i, heights[0].Length - 1, int.MinValue, atlantic, heights);
        for (int j = 0; j < heights[0].Length; j++) 
            DFS(heights.Length - 1, j, int.MinValue, atlantic, heights); 

        foreach (var item in pacific)
        {
            if (!atlantic.Contains(item)) continue;
            result.Add(new List<int>() { item.Item1, item.Item2 });
        }

        return result;
    }

    private void DFS(int i, int j, int prevValue, HashSet<(int i, int j)> ocean, int[][] heights)
    {
        if (i < 0 || j < 0 || i >= heights.Length || j >= heights[0].Length) return;
        if (ocean.Contains((i, j)) || heights[i][j] < prevValue) return;

        ocean.Add((i, j));   

        DFS(i + 1, j, heights[i][j], ocean, heights);
        DFS(i - 1, j, heights[i][j], ocean, heights); 
        DFS(i, j + 1, heights[i][j], ocean, heights);
        DFS(i, j - 1, heights[i][j], ocean, heights);
    }
}
