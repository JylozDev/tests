namespace Models.References.Physics;

[BinarySerializable]
public class PhysicsMaterialConfig
{
	[CompilerGenerated]
	private readonly float <PlayerRestitution>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly float <PlayerFriction>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly float <VehicleRestitution>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly float <VehicleFriction>k__BackingField; //Field offset: 0x1C

	public float PlayerFriction
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float PlayerRestitution
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float VehicleFriction
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float VehicleRestitution
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public PhysicsMaterialConfig(float playerRestitution, float playerFriction, float vehicleRestitution, float vehicleFriction) { }

	[CompilerGenerated]
	public float get_PlayerFriction() { }

	[CompilerGenerated]
	public float get_PlayerRestitution() { }

	[CompilerGenerated]
	public float get_VehicleFriction() { }

	[CompilerGenerated]
	public float get_VehicleRestitution() { }

}

