namespace Game.Battle.EntityModel.BattleCharacter;

[IsReadOnly]
public struct RotationData
{
	[CompilerGenerated]
	private readonly Quaternion <Rotation>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly long <Ts>k__BackingField; //Field offset: 0x10

	public Quaternion Rotation
	{
		[CompilerGenerated]
		 get { } //Length: 10
	}

	public long Ts
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RotationData(Vector3 direction, long ts) { }

	public RotationData(Quaternion rotation, long ts) { }

	public virtual bool Equals(object obj) { }

	public bool Equals(RotationData other) { }

	[CompilerGenerated]
	public Quaternion get_Rotation() { }

	[CompilerGenerated]
	public long get_Ts() { }

	private static float GetDt(long start, long end, long ts) { }

	public virtual int GetHashCode() { }

	public static RotationData Interpolate(RotationData from, RotationData to, long ts) { }

	public static RotationData WithNewTs(RotationData source, long ts) { }

}

