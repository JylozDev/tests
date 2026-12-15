namespace Game.Battle.LocationEffects;

[IsReadOnly]
public struct LocationBreakableHit
{
	[CompilerGenerated]
	private readonly BreakableColliderHitTypeDescription <Type>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Vector3 <LocalPosition>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly Vector3 <LocalDirection>k__BackingField; //Field offset: 0x14

	public Vector3 LocalDirection
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public Vector3 LocalPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public BreakableColliderHitTypeDescription Type
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public LocationBreakableHit(BreakableColliderHitTypeDescription type, Vector3 localPosition, Vector3 localDirection) { }

	[CompilerGenerated]
	public Vector3 get_LocalDirection() { }

	[CompilerGenerated]
	public Vector3 get_LocalPosition() { }

	[CompilerGenerated]
	public BreakableColliderHitTypeDescription get_Type() { }

}

