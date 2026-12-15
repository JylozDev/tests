namespace Models.Utils.Collections.PriorityCollections;

public static class PrioritySet
{

	public static bool Add(PrioritySetData<T> data, T item) { }

	public static PrioritySetData<T> BuildData(IComparer<T> comparer, int capacity = 32) { }

	public static void Clear(PrioritySetData<T> data) { }

	private static void DecSize(PrioritySetData<T> data) { }

	public static T GetNodeByIndex(PrioritySetData<T> data, int index) { }

	private static void HeapifyDown(PrioritySetData<T> data, int i) { }

	private static int HeapifyUp(PrioritySetData<T> data, int i) { }

	private static void IncSize(PrioritySetData<T> data) { }

	public static bool IsEmpty(PrioritySetData<T> data) { }

	public static bool IsValidSort(PrioritySetData<T> data) { }

	private static bool IsValidSortIteration(PrioritySetData<T> data, int i) { }

	public static T Min(PrioritySetData<T> data) { }

	public static bool Remove(PrioritySetData<T> data, T item) { }

	public static int Size(PrioritySetData<T> data) { }

}

