public class MedianFinder
{
    PriorityQueue<int, int> maxHeap; // left (містить на один елемент більше)
    PriorityQueue<int, int> minHeap; // right

    public MedianFinder() 
    {
        minHeap = new(); 
        maxHeap = new(Comparer<int>.Create((a, b) => b.CompareTo(a))); 
    } 
    
    public void AddNum(int num)
    {
        maxHeap.Enqueue(num, num);

        while (minHeap.Count > 0 && maxHeap.Peek() > minHeap.Peek())
        {
            int number = maxHeap.Dequeue();
            minHeap.Enqueue(number, number);
        }

        while (minHeap.Count > 0 && minHeap.Count - maxHeap.Count > 0)
        {
            int number = minHeap.Dequeue();
            maxHeap.Enqueue(number, number);    
        }

        while (maxHeap.Count - minHeap.Count > 1)
        {
            int number = maxHeap.Dequeue();
            minHeap.Enqueue(number, number);    
        }
    }
    
    public double FindMedian()
    {
        if (maxHeap.Count == minHeap.Count) return (maxHeap.Peek() + minHeap.Peek()) / 2.0;   
        else return maxHeap.Peek();
    }
}
