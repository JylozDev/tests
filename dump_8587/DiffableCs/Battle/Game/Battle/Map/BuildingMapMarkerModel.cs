namespace Game.Battle.Map;

public class BuildingMapMarkerModel : IBuildingMapMarkerModel, IMapMarkerModel
{
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Vector3 <PlayerOwnMarkerPosition>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly MapMarkerType <MarkerType>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly BuildingOwner <BuildingOwner>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly BuildingProtector <BuildingProtector>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly MapBuildingDescription <BuildingDescription>k__BackingField; //Field offset: 0x40

	public override MapBuildingDescription BuildingDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override BuildingOwner BuildingOwner
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override BuildingProtector BuildingProtector
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override MapMarkerType MarkerType
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public override Vector3 PlayerOwnMarkerPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public override Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public BuildingMapMarkerModel(Vector3 position, Vector3 playerOwnMarkerPosition, MapBuildingDescription buildingDescription, MapMarkerType markerType, BuildingOwner buildingOwner, BuildingProtector buildingProtector) { }

	[CompilerGenerated]
	public override MapBuildingDescription get_BuildingDescription() { }

	[CompilerGenerated]
	public override BuildingOwner get_BuildingOwner() { }

	[CompilerGenerated]
	public override BuildingProtector get_BuildingProtector() { }

	[CompilerGenerated]
	public override MapMarkerType get_MarkerType() { }

	[CompilerGenerated]
	public override Vector3 get_PlayerOwnMarkerPosition() { }

	[CompilerGenerated]
	public override Vector3 get_Position() { }

}

