namespace Game.Battle.EntityModel.Player;

[IsReadOnly]
public struct ShotArgs
{
	[CompilerGenerated]
	private readonly long <Ts>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly Vector3 <LookDirection>k__BackingField; //Field offset: 0x14

	public Vector3 LookDirection
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public long Ts
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public ShotArgs(long ts, Vector3 position, Vector3 lookDirection) { }

	[CompilerGenerated]
	public Vector3 get_LookDirection() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	[CompilerGenerated]
	public long get_Ts() { }

}

