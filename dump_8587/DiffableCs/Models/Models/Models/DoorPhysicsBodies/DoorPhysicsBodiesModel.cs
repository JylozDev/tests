namespace Models.Models.DoorPhysicsBodies;

public class DoorPhysicsBodiesModel
{
	private readonly List<PhysicsBodyId> _colliderBodies; //Field offset: 0x10
	private readonly Dictionary<PhysicsBodyId, Int32> _breakableColliderBodyToIndex; //Field offset: 0x18
	private readonly Dictionary<Int32, PhysicsBodyId> _breakableColliderIndexToBody; //Field offset: 0x20

	public IEnumerable<PhysicsBodyId> BreakableCollidersBodies
	{
		 get { } //Length: 68
	}

	public int BreakableCollidersCount
	{
		 get { } //Length: 68
	}

	public IEnumerable<PhysicsBodyId> CollidersBodies
	{
		 get { } //Length: 5
	}

	public int CollidersCount
	{
		 get { } //Length: 60
	}

	public DoorPhysicsBodiesModel(List<PhysicsBodyId> colliderBodies, Dictionary<PhysicsBodyId, Int32> breakableColliderBodyToIndex, Dictionary<Int32, PhysicsBodyId> breakableColliderIndexToBody) { }

	public IEnumerable<PhysicsBodyId> get_BreakableCollidersBodies() { }

	public int get_BreakableCollidersCount() { }

	public IEnumerable<PhysicsBodyId> get_CollidersBodies() { }

	public int get_CollidersCount() { }

	public bool TryGetBreakableColliderBodyByIndex(int index, out PhysicsBodyId bodyId) { }

	public bool TryGetBreakableColliderIndexByBody(PhysicsBodyId bodyId, out int index) { }

}

