namespace Models.Utils.Collections.PriorityCollections;

public static class PriorityQueue
{

	public static PriorityQueueData<T> BuildData(IComparer<T> comparer, int capacity = 32) { }

	public static void Clear(PriorityQueueData<T> data) { }

	private static void DecSize(PriorityQueueData<T> data) { }

	public static T Dequeue(PriorityQueueData<T> data) { }

	public static void Enqueue(PriorityQueueData<T> data, T item) { }

	private static void HeapifyDown(PriorityQueueData<T> data, int i) { }

	private static void HeapifyUp(PriorityQueueData<T> data, int i) { }

	private static void IncSize(PriorityQueueData<T> data) { }

	public static bool IsEmpty(PriorityQueueData<T> data) { }

}

