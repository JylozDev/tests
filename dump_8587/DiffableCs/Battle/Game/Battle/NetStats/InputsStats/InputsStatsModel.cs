namespace Game.Battle.NetStats.InputsStats;

public class InputsStatsModel
{
	public readonly int MaxCount; //Field offset: 0x10
	public readonly int MaxValue; //Field offset: 0x14
	private readonly DualDictionaryModel<Int64, LinkedListNode`1<ValueTuple`2<Int32, InputState>>> _nodes; //Field offset: 0x18
	[CompilerGenerated]
	private readonly LinkedList<ValueTuple`2<Int32, InputState>> <Inputs>k__BackingField; //Field offset: 0x20

	public LinkedList<ValueTuple`2<Int32, InputState>> Inputs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InputsStatsModel() { }

	public void AddTickInput(long tickIndex, bool hasInput) { }

	public void Clear() { }

	[CompilerGenerated]
	public LinkedList<ValueTuple`2<Int32, InputState>> get_Inputs() { }

	public void ReceivedInput(long tickIndex, int bufferTime) { }

}

