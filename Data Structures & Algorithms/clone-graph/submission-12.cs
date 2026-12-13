/*
// Definition for a Node.
public class Node {
    public int val;
    public IList<Node> neighbors;

    public Node() {
        val = 0;
        neighbors = new List<Node>();
    }

    public Node(int _val) {
        val = _val;
        neighbors = new List<Node>();
    }

    public Node(int _val, List<Node> _neighbors) {
        val = _val;
        neighbors = _neighbors;
    }
}
*/

public class Solution
{
    Dictionary<Node, Node> nodes = new(); // original : copy
    HashSet<Node> visited = new(); // original nodes

    public Node CloneGraph(Node node)
    {
        if (node is null) return null;

        nodes[node] = new Node(node.val, new List<Node>());

        Queue<Node> q = new(); // original nodes
        q.Enqueue(node);

        while (q.Count > 0)
        {
            int count = q.Count;
            for (int i = 0; i < count; i++)
            {
                var original = q.Dequeue();
                if (visited.Contains(original)) continue;

                visited.Add(original);
                List<Node> copyNeighbors = new();

                foreach (var neigh in original.neighbors)   
                {
                    q.Enqueue(neigh);
                    var copy = nodes.ContainsKey(neigh) ? 
                        nodes[neigh] : new Node(neigh.val, new List<Node>());

                    copyNeighbors.Add(copy);
                    nodes[neigh] = copy;
                }             

                nodes[original].neighbors = copyNeighbors;
            }             
        }

        return nodes[node];
    }
}








