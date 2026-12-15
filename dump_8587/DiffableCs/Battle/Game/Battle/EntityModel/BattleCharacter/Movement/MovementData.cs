namespace Game.Battle.EntityModel.BattleCharacter.Movement;

[IsReadOnly]
public struct MovementData
{
	[CompilerGenerated]
	private readonly float <X>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly float <Y>k__BackingField; //Field offset: 0x4
	[CompilerGenerated]
	private readonly float <Z>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private readonly float <Vx>k__BackingField; //Field offset: 0xC
	[CompilerGenerated]
	private readonly float <Vz>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly long <Dt>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly long <Ts>k__BackingField; //Field offset: 0x20

	public long Dt
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long Ts
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public float Vx
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float Vz
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float X
	{
		[CompilerGenerated]
		 get { } //Length: 523
	}

	public float Y
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public float Z
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public MovementData(float x, float y, float z, float vX, float vZ, long dt, long ts) { }

	[CompilerGenerated]
	public long get_Dt() { }

	[CompilerGenerated]
	public long get_Ts() { }

	[CompilerGenerated]
	public float get_Vx() { }

	[CompilerGenerated]
	public float get_Vz() { }

	[CompilerGenerated]
	public float get_X() { }

	[CompilerGenerated]
	public float get_Y() { }

	[CompilerGenerated]
	public float get_Z() { }

	private static float GetDt(long start, long end, long ts) { }

	public static MovementData Lerp(MovementData from, MovementData to, long ts) { }

	public static MovementData LerpInto(MovementData to, long ts) { }

	public virtual string ToString() { }

	public Vector3 ToVector3() { }

}

