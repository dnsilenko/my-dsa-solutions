public class Solution
{
    public int EraseOverlapIntervals(int[][] intervals)
    {
        Array.Sort(intervals, (a, b) => a[0].CompareTo(b[0])); // сортуємо за початком    
        int counter = 0, end = intervals[0][1];

        for (int i = 1; i < intervals.Length; i++)
        {
            if (intervals[i][0] < end) // якщо інтервали перекриваються
            {
                counter++; // рахуємо кількість тих - що необхідно прибрати 
                
                end = Math.Min(end, intervals[i][1]); 
            }
            else end = intervals[i][1]; 
        }

        return counter; 
    }
}
