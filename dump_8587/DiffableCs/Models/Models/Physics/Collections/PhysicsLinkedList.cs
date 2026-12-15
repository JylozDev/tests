namespace Models.Physics.Collections;

public static class PhysicsLinkedList
{

	public static int Add(PhysicsLinkedListData<T> data) { }

	public static PhysicsLinkedListData<T> Build(int capacity) { }

	public static void Clear(PhysicsLinkedListData<T> data) { }

	public static int GetNextId(PhysicsLinkedListData<T> data) { }

	public static void Remove(PhysicsLinkedListData<T> data, int id) { }

	public static void Sort(PhysicsLinkedListData<T> data, Func<T[], Int32, Int32, Int32> comparator) { }

}

