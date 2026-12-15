namespace Models.Data.DefenseBlock;

public class DefenseBlockDatabaseData : CompositeData
{
	[CompilerGenerated]
	private readonly DefenseBlockDefenseModuleSlotsData <DefenseModuleSlots>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly DefenseBlockSpecialModuleSlotsData <SpecialModuleSlots>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <DefensePoints>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly TimestampData <RaidLockTs>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly BoolData <IsRaided>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly StringData <RaidId>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly BoolData <NeedSendRaidLockEndAnalytics>k__BackingField; //Field offset: 0x50

	public DefenseBlockDefenseModuleSlotsData DefenseModuleSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> DefensePoints
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BoolData IsRaided
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BoolData NeedSendRaidLockEndAnalytics
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public StringData RaidId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TimestampData RaidLockTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DefenseBlockSpecialModuleSlotsData SpecialModuleSlots
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DefenseBlockDatabaseData() { }

	[CompilerGenerated]
	public DefenseBlockDefenseModuleSlotsData get_DefenseModuleSlots() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_DefensePoints() { }

	[CompilerGenerated]
	public BoolData get_IsRaided() { }

	[CompilerGenerated]
	public BoolData get_NeedSendRaidLockEndAnalytics() { }

	[CompilerGenerated]
	public StringData get_RaidId() { }

	[CompilerGenerated]
	public TimestampData get_RaidLockTs() { }

	[CompilerGenerated]
	public DefenseBlockSpecialModuleSlotsData get_SpecialModuleSlots() { }

}

