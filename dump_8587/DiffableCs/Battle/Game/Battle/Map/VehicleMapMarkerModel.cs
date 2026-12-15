namespace Game.Battle.Map;

public class VehicleMapMarkerModel : MovableMapMarkerModel, IUserColorTypeMarkerModel
{
	private readonly Func<UserColorType> _getUserColorType; //Field offset: 0x30
	[CompilerGenerated]
	private List<Int32> <InVehiclePartyIndexes>k__BackingField; //Field offset: 0x38

	public private List<Int32> InVehiclePartyIndexes
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public override UserColorType UserColorType
	{
		 get { } //Length: 37
	}

	public VehicleMapMarkerModel(MapMarkerType markerType, IPositionModel movementModel, Func<UserColorType> getUserColorType) { }

	[CompilerGenerated]
	public List<Int32> get_InVehiclePartyIndexes() { }

	public override UserColorType get_UserColorType() { }

	[CompilerGenerated]
	private void set_InVehiclePartyIndexes(List<Int32> value) { }

}

