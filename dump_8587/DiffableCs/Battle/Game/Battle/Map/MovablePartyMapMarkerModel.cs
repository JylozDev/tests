namespace Game.Battle.Map;

public class MovablePartyMapMarkerModel : MovableMapMarkerModel, IPartyMapMarkerModel
{
	[CompilerGenerated]
	private readonly int <PartyIndex>k__BackingField; //Field offset: 0x30

	public override int PartyIndex
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public MovablePartyMapMarkerModel(MapMarkerType markerType, IPositionModel movementModel, IRotationModel rotationModel, bool isRad, int partyIndex) { }

	[CompilerGenerated]
	public override int get_PartyIndex() { }

}

