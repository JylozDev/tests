namespace Models.Data.Role;

public class RobbersRoleData : CompositeData, IRoleData, IData
{
	[CompilerGenerated]
	private readonly MapVehiclesData <MapCopVehicles>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly LocationEventData <LocationEvent>k__BackingField; //Field offset: 0x28

	public LocationEventData LocationEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public MapVehiclesData MapCopVehicles
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RobbersRoleData(MapVehiclesData mapCopVehicles, LocationDescription location) { }

	[CompilerGenerated]
	public LocationEventData get_LocationEvent() { }

	[CompilerGenerated]
	public MapVehiclesData get_MapCopVehicles() { }

}

