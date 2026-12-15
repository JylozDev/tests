namespace Models.Physics.Collections;

public static class PhysicsQueue
{
	public const int NullPointer = -1; //Field offset: 0x0

	public static PhysicsQueueData<T> Build(int capacity) { }

	public static PhysicsQueueData<T> Build() { }

	public static void Clear(PhysicsQueueData<T> data) { }

	public static T Dequeue(PhysicsQueueData<T> data) { }

	public static T Enqueue(PhysicsQueueData<T> data) { }

	private static void Expand(PhysicsQueueData<T> data, int capacity) { }

	public static int GetSize(PhysicsQueueData<T> data) { }

}

