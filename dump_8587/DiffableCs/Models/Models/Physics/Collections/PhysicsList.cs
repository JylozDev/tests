namespace Models.Physics.Collections;

public static class PhysicsList
{

	public static int Add(PhysicsListData<T> data) { }

	public static int Add(PhysicsListData<T> data, int n) { }

	public static PhysicsListData<T> Build(int capacity) { }

	private static PhysicsListData<T> Build() { }

	public static void Clear(PhysicsListData<T> data) { }

	private static void Expand(PhysicsListData<T> data, int capacity) { }

	public static void Remove(PhysicsListData<T> data, int index) { }

}

