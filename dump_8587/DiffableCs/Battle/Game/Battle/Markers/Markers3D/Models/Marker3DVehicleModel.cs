namespace Game.Battle.Markers.Markers3D.Models;

public sealed class Marker3DVehicleModel : Marker3DModel
{
	[CompilerGenerated]
	private readonly FlagComponent <IsPlayerInParty>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly PartyMemberComponent <PartyMember>k__BackingField; //Field offset: 0x28

	public FlagComponent IsPlayerInParty
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public PartyMemberComponent PartyMember
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Marker3DVehicleModel(MapMarkerType markerType, Vector3 position) { }

	[CompilerGenerated]
	public FlagComponent get_IsPlayerInParty() { }

	[CompilerGenerated]
	public PartyMemberComponent get_PartyMember() { }

}

