/**
 * Definition of Interval:
 * public class Interval {
 *     public int start, end;
 *     public Interval(int start, int end) {
 *         this.start = start;
 *         this.end = end;
 *     }
 * }
 */

public class Solution
{
    public int MinMeetingRooms(List<Interval> intervals)
    {
        intervals.Sort((a, b) => a.start.CompareTo(b.start)); // сортуємо за початком

        PriorityQueue<int, int> minHeap = new();
        int counter = 0;

        for (int i = 0; i < intervals.Count; i++)
        {
            minHeap.Enqueue(intervals[i].end, intervals[i].end);

            if (intervals[i].start >= minHeap.Peek()) 
            {
                minHeap.Dequeue();
                continue;
            }

            if (intervals[i].start < minHeap.Peek()) counter++;
        }

        return counter;
    }
}