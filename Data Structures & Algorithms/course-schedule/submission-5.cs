public class Solution
{
    Dictionary<int, List<int>> courses = new(); // курс : які відкриває
    HashSet<int> cache = new();
    HashSet<int> visited = new();

    public bool CanFinish(int numCourses, int[][] prerequisites)
    {
        foreach (var prerequisite in prerequisites) 
        {
            if (!courses.ContainsKey(prerequisite[1])) courses[prerequisite[1]] = new();
            courses[prerequisite[1]].Add(prerequisite[0]);
        }

        for (int i = 0; i < numCourses; i++)
            if (!IsValid(i, visited)) return false; 

        return true; 
    } 

    private bool IsValid(int course, HashSet<int> visited) 
    {
        if (cache.Contains(course)) return true;
        if (visited.Contains(course)) return false; 
        if (!courses.ContainsKey(course)) return true; 

        visited.Add(course);    
        foreach (int c in courses[course])
        {
            if (!IsValid(c, visited)) return false; 
        }

        visited.Remove(course);
        cache.Add(course);

        return true; 
    }
}
