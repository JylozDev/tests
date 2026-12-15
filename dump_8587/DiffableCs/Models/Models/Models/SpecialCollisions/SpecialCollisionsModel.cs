namespace Models.Models.SpecialCollisions;

public class SpecialCollisionsModel
{
	[CompilerGenerated]
	private readonly PhysicsLinkedListData<CarVsCarSpecialCollisionData> <CarVsCarCollisionsData>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly PhysicsLinkedListData<VehicleVsCharacterSpecialCollisionData> <VehicleVsCharacterCollisionsData>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly PhysicsLinkedListData<VehicleVsBreakableColliderSpecialCollisionData> <VehicleVsBreakableColliderCollisionsData>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly PhysicsLinkedListData<VehicleVsDoorSpecialCollisionData> <VehicleVsDoorCollisionsData>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly PhysicsLinkedListData<KinematicVsCharacterSpecialCollisionData> <KinematicVsCharacterCollisionData>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly PhysicsLinkedListData<KinematicVsVehicleSpecialCollisionData> <KinematicVsVehicleCollisionData>k__BackingField; //Field offset: 0x38

	public PhysicsLinkedListData<CarVsCarSpecialCollisionData> CarVsCarCollisionsData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PhysicsLinkedListData<KinematicVsCharacterSpecialCollisionData> KinematicVsCharacterCollisionData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PhysicsLinkedListData<KinematicVsVehicleSpecialCollisionData> KinematicVsVehicleCollisionData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PhysicsLinkedListData<VehicleVsBreakableColliderSpecialCollisionData> VehicleVsBreakableColliderCollisionsData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PhysicsLinkedListData<VehicleVsCharacterSpecialCollisionData> VehicleVsCharacterCollisionsData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PhysicsLinkedListData<VehicleVsDoorSpecialCollisionData> VehicleVsDoorCollisionsData
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SpecialCollisionsModel(int capacity = 16) { }

	public void ClearAllRegisteredCollisions() { }

	[CompilerGenerated]
	public PhysicsLinkedListData<CarVsCarSpecialCollisionData> get_CarVsCarCollisionsData() { }

	[CompilerGenerated]
	public PhysicsLinkedListData<KinematicVsCharacterSpecialCollisionData> get_KinematicVsCharacterCollisionData() { }

	[CompilerGenerated]
	public PhysicsLinkedListData<KinematicVsVehicleSpecialCollisionData> get_KinematicVsVehicleCollisionData() { }

	[CompilerGenerated]
	public PhysicsLinkedListData<VehicleVsBreakableColliderSpecialCollisionData> get_VehicleVsBreakableColliderCollisionsData() { }

	[CompilerGenerated]
	public PhysicsLinkedListData<VehicleVsCharacterSpecialCollisionData> get_VehicleVsCharacterCollisionsData() { }

	[CompilerGenerated]
	public PhysicsLinkedListData<VehicleVsDoorSpecialCollisionData> get_VehicleVsDoorCollisionsData() { }

	public CarVsCarSpecialCollisionData RegisterCarVsCarCollision() { }

	public KinematicVsCharacterSpecialCollisionData RegisterKinematicVsCharacterCollision() { }

	public KinematicVsVehicleSpecialCollisionData RegisterKinematicVsVehicleCollision() { }

	public VehicleVsBreakableColliderSpecialCollisionData RegisterVehicleVsBreakableColliderCollision() { }

	public VehicleVsCharacterSpecialCollisionData RegisterVehicleVsCharacterCollision() { }

	public VehicleVsDoorSpecialCollisionData RegisterVehicleVsDoorCollision() { }

}

