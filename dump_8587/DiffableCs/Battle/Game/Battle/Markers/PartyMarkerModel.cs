namespace Game.Battle.Markers;

public class PartyMarkerModel : IMarkerModel, IPartyMapMarkerModel
{
	[CompilerGenerated]
	private readonly int <PartyIndex>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Marker <Marker>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <ForceRemove>k__BackingField; //Field offset: 0x24

	public override bool ForceRemove
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public override bool Loop
	{
		 get { } //Length: 3
	}

	public override Marker Marker
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public override int PartyIndex
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public override Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public PartyMarkerModel(Marker marker, Vector3 position, int partyIndex) { }

	[CompilerGenerated]
	public override bool get_ForceRemove() { }

	public override bool get_Loop() { }

	[CompilerGenerated]
	public override Marker get_Marker() { }

	[CompilerGenerated]
	public override int get_PartyIndex() { }

	[CompilerGenerated]
	public override Vector3 get_Position() { }

	[CompilerGenerated]
	public override void set_ForceRemove(bool value) { }

}

