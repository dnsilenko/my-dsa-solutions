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

        for (int i = 0; i < numCourses; i++) if (CycleDetected(i)) return false; 

        return true; 
    } 

    private bool CycleDetected(int course) 
    {
        if (cache.Contains(course)) return false;
        if (visited.Contains(course)) return true; 
        if (!courses.ContainsKey(course)) return false; 

        visited.Add(course);    
        foreach (int c in courses[course]) if (CycleDetected(c)) return true; 

        visited.Remove(course);
        cache.Add(course);

        return false; 
    }
}
