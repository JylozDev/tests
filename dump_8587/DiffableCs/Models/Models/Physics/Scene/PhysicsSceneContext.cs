namespace Models.Physics.Scene;

public class PhysicsSceneContext
{
	[CompilerGenerated]
	private readonly PhysicsSceneSettingsDescription <Settings>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IBVHTree <BvhTree>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IPhysicsRegularGrid <RegularGrid>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IBroadPhaseContacts <BroadPhaseContacts>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPhysicsRaycaster <Raycaster>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPhysicsOverlaps <Overlaps>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IPhysicsInertiaTensorCalculator <InertiaTensorCalculator>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly float <PhysicsTickDeltaTime>k__BackingField; //Field offset: 0x48

	public IBroadPhaseContacts BroadPhaseContacts
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IBVHTree BvhTree
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPhysicsInertiaTensorCalculator InertiaTensorCalculator
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPhysicsOverlaps Overlaps
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public float PhysicsTickDeltaTime
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public IPhysicsRaycaster Raycaster
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPhysicsRegularGrid RegularGrid
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PhysicsSceneSettingsDescription Settings
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PhysicsSceneContext(PhysicsSceneSettingsDescription settings, IBVHTree bvhTree, IBroadPhaseContacts broadPhaseContacts, float physicsTickDeltaTime, IPhysicsRaycaster raycaster, IPhysicsInertiaTensorCalculator inertiaTensorCalculator, IPhysicsRegularGrid regularGrid, IPhysicsOverlaps overlaps) { }

	[CompilerGenerated]
	public IBroadPhaseContacts get_BroadPhaseContacts() { }

	[CompilerGenerated]
	public IBVHTree get_BvhTree() { }

	[CompilerGenerated]
	public IPhysicsInertiaTensorCalculator get_InertiaTensorCalculator() { }

	[CompilerGenerated]
	public IPhysicsOverlaps get_Overlaps() { }

	[CompilerGenerated]
	public float get_PhysicsTickDeltaTime() { }

	[CompilerGenerated]
	public IPhysicsRaycaster get_Raycaster() { }

	[CompilerGenerated]
	public IPhysicsRegularGrid get_RegularGrid() { }

	[CompilerGenerated]
	public PhysicsSceneSettingsDescription get_Settings() { }

}

