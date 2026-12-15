namespace Game.Battle.EntityModel.Player;

public class HitsCacheModel
{
	public const long MaskActualDuration = 300; //Field offset: 0x0
	public readonly Queue<ValueTuple`2<Int64, Int64>> Ticks; //Field offset: 0x10
	[CompilerGenerated]
	private long <LastMask>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private long <LastTick>k__BackingField; //Field offset: 0x20

	public long LastMask
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public long LastTick
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public HitsCacheModel() { }

	[CompilerGenerated]
	public long get_LastMask() { }

	[CompilerGenerated]
	public long get_LastTick() { }

	[CompilerGenerated]
	public void set_LastMask(long value) { }

	[CompilerGenerated]
	public void set_LastTick(long value) { }

}

