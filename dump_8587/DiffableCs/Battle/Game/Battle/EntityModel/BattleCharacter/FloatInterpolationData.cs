namespace Game.Battle.EntityModel.BattleCharacter;

[IsReadOnly]
public struct FloatInterpolationData
{
	[CompilerGenerated]
	private readonly float <Data>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly long <Ts>k__BackingField; //Field offset: 0x8

	public float Data
	{
		[CompilerGenerated]
		 get { } //Length: 523
	}

	public long Ts
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public FloatInterpolationData(float data, long ts) { }

	public virtual bool Equals(object obj) { }

	public bool Equals(FloatInterpolationData other) { }

	[CompilerGenerated]
	public float get_Data() { }

	[CompilerGenerated]
	public long get_Ts() { }

	private static float GetDt(long start, long end, long ts) { }

	public virtual int GetHashCode() { }

	public static FloatInterpolationData Interpolate(FloatInterpolationData from, FloatInterpolationData to, long ts) { }

	public static FloatInterpolationData WithNewTs(FloatInterpolationData source, long ts) { }

}

