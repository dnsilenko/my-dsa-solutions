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

        if (minHeap.Count > 0 && maxHeap.Peek() > minHeap.Peek()) // зліва більше значення
        {
            int number = maxHeap.Dequeue();
            minHeap.Enqueue(number, number);
        }

        if (maxHeap.Count > minHeap.Count + 1)
        {
            int number = maxHeap.Dequeue();
            minHeap.Enqueue(number, number);    
        }

        if (minHeap.Count > maxHeap.Count + 1)
        {
            int number = minHeap.Dequeue();
            maxHeap.Enqueue(number, number);    
        }
    }
    
    public double FindMedian()
    {
        if (maxHeap.Count > minHeap.Count) return maxHeap.Peek();
        else if (minHeap.Count > maxHeap.Count) return minHeap.Peek();

        return (maxHeap.Peek() + minHeap.Peek()) / 2.0;
    }
}