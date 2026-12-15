namespace Models.References.TimeEffect;

[BinarySerializable]
public class TimeEffectDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly Func<TimeEffectTypeDescription> <TypeFunc>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly long <Period>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly int <TicksCount>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly long <TotalDuration>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly int <Health>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly bool <IsHealth>k__BackingField; //Field offset: 0x44

	public int Health
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public bool IsHealth
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long Period
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int TicksCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public long TotalDuration
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TimeEffectTypeDescription Type
	{
		 get { } //Length: 37
	}

	public Func<TimeEffectTypeDescription> TypeFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TimeEffectDescription(string id, int index, Func<TimeEffectTypeDescription> typeFunc, long period, int ticksCount, int health) { }

	[CompilerGenerated]
	public int get_Health() { }

	[CompilerGenerated]
	public bool get_IsHealth() { }

	[CompilerGenerated]
	public long get_Period() { }

	[CompilerGenerated]
	public int get_TicksCount() { }

	[CompilerGenerated]
	public long get_TotalDuration() { }

	public TimeEffectTypeDescription get_Type() { }

	[CompilerGenerated]
	public Func<TimeEffectTypeDescription> get_TypeFunc() { }

}

