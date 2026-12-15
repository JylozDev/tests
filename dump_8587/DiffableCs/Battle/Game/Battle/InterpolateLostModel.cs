namespace Game.Battle;

internal class InterpolateLostModel
{
	private const int MaxCount = 200; //Field offset: 0x0
	private readonly Queue<ValueTuple`2<Int64, Int64>> _queue; //Field offset: 0x10
	[CompilerGenerated]
	private float <Val>k__BackingField; //Field offset: 0x18

	public private float Val
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public InterpolateLostModel() { }

	public void Add(long send, long lost) { }

	[CompilerGenerated]
	public float get_Val() { }

	[CompilerGenerated]
	private void set_Val(float value) { }

}

