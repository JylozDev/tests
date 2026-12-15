namespace Game.Battle.EntityModel.Player;

public class ReceivedDamageModel
{
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"tick", "DamageType", "source"})]
	public readonly Queue<ValueTuple`3<Int64, DamageType, DamageSource>> Ticks; //Field offset: 0x10
	[CompilerGenerated]
	private long <LastUsedTick>k__BackingField; //Field offset: 0x18

	public long LastUsedTick
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public ReceivedDamageModel() { }

	[CompilerGenerated]
	public long get_LastUsedTick() { }

	[CompilerGenerated]
	public void set_LastUsedTick(long value) { }

}

