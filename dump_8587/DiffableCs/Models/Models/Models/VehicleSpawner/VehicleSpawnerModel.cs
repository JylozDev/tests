namespace Models.Models.VehicleSpawner;

public class VehicleSpawnerModel
{
	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly VehicleTypeDescription <VehicleType>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly VehicleSpawnerPointsModel <VehicleSpawnerPoints>k__BackingField; //Field offset: 0x30

	public int EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public VehicleSpawnerPointsModel VehicleSpawnerPoints
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VehicleTypeDescription VehicleType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VehicleSpawnerModel(int entityId, VehicleTypeDescription vehicleType, Vector3 position, IReadOnlyList<OrientedPoint> pointsTransforms) { }

	[CompilerGenerated]
	public int get_EntityId() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	[CompilerGenerated]
	public VehicleSpawnerPointsModel get_VehicleSpawnerPoints() { }

	[CompilerGenerated]
	public VehicleTypeDescription get_VehicleType() { }

}

