public class Solution
{
    Dictionary<int, List<int>> courses = new(); // курс : які відкриває

    public bool CanFinish(int numCourses, int[][] prerequisites)
    {
        foreach (var prerequisite in prerequisites) 
        {
            if (!courses.ContainsKey(prerequisite[1])) courses[prerequisite[1]] = new();
            courses[prerequisite[1]].Add(prerequisite[0]);
        }

        for (int i = 0; i < numCourses; i++) if (CycleDetected(i, new HashSet<int>())) return false; 

        return true; 
    } 

    private bool CycleDetected(int course, HashSet<int> visited) 
    {
        if (!courses.ContainsKey(course)) return false; 
        if (visited.Contains(course)) return true; 

        visited.Add(course);    
        foreach (int c in courses[course]) if (CycleDetected(c, visited)) return true; 

        courses.Remove(course);
        return false; 
    }
}
