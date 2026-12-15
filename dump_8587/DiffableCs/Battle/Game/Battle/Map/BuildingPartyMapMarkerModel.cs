namespace Game.Battle.Map;

public class BuildingPartyMapMarkerModel : BuildingMapMarkerModel, IPartyMapMarkerModel
{
	[CompilerGenerated]
	private readonly int <PartyIndex>k__BackingField; //Field offset: 0x48

	public override int PartyIndex
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public BuildingPartyMapMarkerModel(Vector3 position, Vector3 playerOwnMarkerPosition, MapBuildingDescription buildingDescription, MapMarkerType markerType, BuildingOwner buildingOwner, BuildingProtector buildingProtector, int partyIndex) { }

	[CompilerGenerated]
	public override int get_PartyIndex() { }

}

