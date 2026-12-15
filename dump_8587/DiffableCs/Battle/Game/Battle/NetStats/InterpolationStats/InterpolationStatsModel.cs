namespace Game.Battle.NetStats.InterpolationStats;

public class InterpolationStatsModel
{
	public readonly int MaxCount; //Field offset: 0x10
	public readonly int MaxValue; //Field offset: 0x14
	[CompilerGenerated]
	private readonly LinkedList<ValueTuple`2<Int32, InterpolationState>> <SpareTimeHistory>k__BackingField; //Field offset: 0x18

	public LinkedList<ValueTuple`2<Int32, InterpolationState>> SpareTimeHistory
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InterpolationStatsModel() { }

	public void AddSpareTime(int time) { }

	public void Clear() { }

	[CompilerGenerated]
	public LinkedList<ValueTuple`2<Int32, InterpolationState>> get_SpareTimeHistory() { }

}

