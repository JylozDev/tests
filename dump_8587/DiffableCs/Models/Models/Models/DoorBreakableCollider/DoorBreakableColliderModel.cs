namespace Models.Models.DoorBreakableCollider;

public class DoorBreakableColliderModel
{
	private readonly IPrimitiveData<Boolean> _isBroken; //Field offset: 0x10
	[CompilerGenerated]
	private readonly DoorBreakableColliderDescription <Description>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly PhysicsBodyId <BodyId>k__BackingField; //Field offset: 0x20

	public PhysicsBodyId BodyId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DoorBreakableColliderDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsBroken
	{
		 get { } //Length: 70
		 set { } //Length: 73
	}

	public DoorBreakableColliderModel(DoorBreakableColliderDescription description, IPrimitiveData<Boolean> isBroken, PhysicsBodyId bodyId) { }

	[CompilerGenerated]
	public PhysicsBodyId get_BodyId() { }

	[CompilerGenerated]
	public DoorBreakableColliderDescription get_Description() { }

	public bool get_IsBroken() { }

	public void set_IsBroken(bool value) { }

}

