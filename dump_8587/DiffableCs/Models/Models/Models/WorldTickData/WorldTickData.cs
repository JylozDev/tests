namespace Models.Models.WorldTickData;

public class WorldTickData
{
	[CompilerGenerated]
	private readonly HashSet<Int32> <MovedEntities>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly HashSet<Int32> <TriggeredAlarms>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Offset", "SimulatedTickIndex"})]
	private readonly HashSet<ValueTuple`2<Int32, Int64>> <HitBoxesInterpolateTimes>k__BackingField; //Field offset: 0x20

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"Offset", "SimulatedTickIndex"})]
	public HashSet<ValueTuple`2<Int32, Int64>> HitBoxesInterpolateTimes
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HashSet<Int32> MovedEntities
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HashSet<Int32> TriggeredAlarms
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public WorldTickData() { }

	[CompilerGenerated]
	public HashSet<ValueTuple`2<Int32, Int64>> get_HitBoxesInterpolateTimes() { }

	[CompilerGenerated]
	public HashSet<Int32> get_MovedEntities() { }

	[CompilerGenerated]
	public HashSet<Int32> get_TriggeredAlarms() { }

}

