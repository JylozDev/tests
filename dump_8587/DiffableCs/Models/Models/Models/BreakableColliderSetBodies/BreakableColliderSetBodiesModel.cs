namespace Models.Models.BreakableColliderSetBodies;

public class BreakableColliderSetBodiesModel
{
	private readonly Dictionary<PhysicsBodyId, Int32> _bodyToIndex; //Field offset: 0x10
	private readonly Dictionary<Int32, PhysicsBodyId> _indexToBody; //Field offset: 0x18

	public BreakableColliderSetBodiesModel() { }

	public void Add(PhysicsBodyId bodyId, int index) { }

	public PhysicsBodyId GetBodyByIndex(int index) { }

	public int GetIndexByBody(PhysicsBodyId bodyId) { }

	public void Remove(PhysicsBodyId bodyId) { }

	public bool TryGetBodyByIndex(int index, out PhysicsBodyId bodyId) { }

	public bool TryGetIndexByBody(PhysicsBodyId bodyId, out int index) { }

}

