namespace Game.Battle.Entities.Vehicles.Models;

public abstract class VehicleClientModel
{
	[CompilerGenerated]
	private readonly SetMovementModel <Position>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly VehicleRotationModel <Rotation>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly VehicleSuspensionLimitCollisionModel <SuspensionLimitCollision>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly TimelineTimeOffsetTargetModel <TimeOffsetTarget>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly TimelineTimeOffsetModel <TimeOffset>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly EntityDeadReckoningModel <DeadReckoning>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private float <SqrDistanceToPlayer>k__BackingField; //Field offset: 0x40

	public EntityDeadReckoningModel DeadReckoning
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SetMovementModel Position
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VehicleRotationModel Rotation
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public float SqrDistanceToPlayer
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public VehicleSuspensionLimitCollisionModel SuspensionLimitCollision
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TimelineTimeOffsetModel TimeOffset
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TimelineTimeOffsetTargetModel TimeOffsetTarget
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	protected VehicleClientModel() { }

	[CompilerGenerated]
	public EntityDeadReckoningModel get_DeadReckoning() { }

	[CompilerGenerated]
	public SetMovementModel get_Position() { }

	[CompilerGenerated]
	public VehicleRotationModel get_Rotation() { }

	[CompilerGenerated]
	public float get_SqrDistanceToPlayer() { }

	[CompilerGenerated]
	public VehicleSuspensionLimitCollisionModel get_SuspensionLimitCollision() { }

	[CompilerGenerated]
	public TimelineTimeOffsetModel get_TimeOffset() { }

	[CompilerGenerated]
	public TimelineTimeOffsetTargetModel get_TimeOffsetTarget() { }

	[CompilerGenerated]
	public void set_SqrDistanceToPlayer(float value) { }

}

