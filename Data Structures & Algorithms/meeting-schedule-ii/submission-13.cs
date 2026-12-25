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

        PriorityQueue<int, int> minHeap = new(); // кінець останньої конференції
        int counter = 0; // кількість необхідних кімнат

        foreach (var interval in intervals)
        {
            minHeap.Enqueue(interval.end, interval.end); 

            // якщо поточна 
            if (interval.start >= minHeap.Peek()) minHeap.Dequeue(); 
            else if (interval.start < minHeap.Peek()) counter++;
        }

        return counter;
    }
}