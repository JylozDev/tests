namespace Models.Models.MapVehicle;

public class MapVehicleModel
{
	[CompilerGenerated]
	private readonly BattleEntityIdModel <EntityId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly VehicleMapTransformModel <MapTransform>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IPrimitiveModel<VehicleTypeDescription> <VehicleType>k__BackingField; //Field offset: 0x20

	public BattleEntityIdModel EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VehicleMapTransformModel MapTransform
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveModel<VehicleTypeDescription> VehicleType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MapVehicleModel(MapVehicleData mapVehicleData) { }

	[CompilerGenerated]
	public BattleEntityIdModel get_EntityId() { }

	[CompilerGenerated]
	public VehicleMapTransformModel get_MapTransform() { }

	[CompilerGenerated]
	public IPrimitiveModel<VehicleTypeDescription> get_VehicleType() { }

}

