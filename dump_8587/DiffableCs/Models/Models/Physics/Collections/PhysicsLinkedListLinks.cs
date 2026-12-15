namespace Models.Physics.Collections;

public static class PhysicsLinkedListLinks
{
	public const int NullNode = -1; //Field offset: 0x0

	public static int Add(PhysicsLinkedListLinksData data) { }

	private static int AllocateNode(PhysicsLinkedListLinksData data) { }

	public static PhysicsLinkedListLinksData Build(int capacity) { }

	private static PhysicsLinkedListLinksData Build() { }

	public static void Clear(PhysicsLinkedListLinksData data) { }

	private static void Expand(PhysicsLinkedListLinksData data, int capacity) { }

	private static void FreeNode(PhysicsLinkedListLinksData data, int id) { }

	public static int GetNextId(PhysicsLinkedListLinksData data) { }

	public static void Remove(PhysicsLinkedListLinksData data, int id) { }

}

