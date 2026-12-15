namespace Game.Battle.Markers;

public class PartyFirstLookMarkerModel : IMarkerModel, IFirstLookMarkerModel, IPartyMapMarkerModel
{
	private readonly HashSet<Collider> _targetColliders; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Marker <Marker>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Vector3 <Position>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private bool <ForceRemove>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly HashSet<Collider> <TargetColliders>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly float <RaycastLength>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private bool <HasSeenMarker>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private readonly int <PartyIndex>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly long <StartTs>k__BackingField; //Field offset: 0x48
	private Vector3 _lastTargetColliderPosition; //Field offset: 0x50

	public override bool ForceRemove
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public override bool HasSeenMarker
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
		 get { } //Length: 4
	}

	public override Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		 set { } //Length: 16
	}

	public override float RaycastLength
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public override long StartTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override Vector3 TargetColliderPosition
	{
		 get { } //Length: 130
	}

	public override HashSet<Collider> TargetColliders
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override bool UseGlowAnimation
	{
		 get { } //Length: 3
	}

	public PartyFirstLookMarkerModel(Marker marker, Vector3 position, HashSet<Collider> targetColliders, float raycastLength, int partyIndex, long startTs) { }

	[CompilerGenerated]
	public override bool get_ForceRemove() { }

	[CompilerGenerated]
	public override bool get_HasSeenMarker() { }

	public override bool get_Loop() { }

	[CompilerGenerated]
	public override Marker get_Marker() { }

	[CompilerGenerated]
	public override int get_PartyIndex() { }

	[CompilerGenerated]
	public override Vector3 get_Position() { }

	[CompilerGenerated]
	public override float get_RaycastLength() { }

	[CompilerGenerated]
	public override long get_StartTs() { }

	public override Vector3 get_TargetColliderPosition() { }

	[CompilerGenerated]
	public override HashSet<Collider> get_TargetColliders() { }

	public override bool get_UseGlowAnimation() { }

	[CompilerGenerated]
	public override void set_ForceRemove(bool value) { }

	[CompilerGenerated]
	public override void set_HasSeenMarker(bool value) { }

	[CompilerGenerated]
	public void set_Position(Vector3 value) { }

}

