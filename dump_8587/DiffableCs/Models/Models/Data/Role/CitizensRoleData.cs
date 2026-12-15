namespace Models.Data.Role;

public class CitizensRoleData : CompositeData, IRoleData, IData
{
	[CompilerGenerated]
	private readonly MapVehiclesData <MapCopVehicles>k__BackingField; //Field offset: 0x20

	public MapVehiclesData MapCopVehicles
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CitizensRoleData(MapVehiclesData mapCopVehicles) { }

	[CompilerGenerated]
	public MapVehiclesData get_MapCopVehicles() { }

}

