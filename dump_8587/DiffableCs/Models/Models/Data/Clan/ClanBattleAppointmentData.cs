namespace Models.Data.Clan;

public class ClanBattleAppointmentData : CompositeData
{
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <PeriodIndex>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<Boolean> <IsDefender>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <ClanId>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <ClanTag>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <ClanName>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly IPrimitiveData<ClanEmblemDescription> <ClanEmblem>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <StartOffsetIndex>k__BackingField; //Field offset: 0x50

	public IPrimitiveData<ClanEmblemDescription> ClanEmblem
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<String> ClanId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<String> ClanName
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<String> ClanTag
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Boolean> IsDefender
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> PeriodIndex
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> StartOffsetIndex
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ClanBattleAppointmentData() { }

	[CompilerGenerated]
	public IPrimitiveData<ClanEmblemDescription> get_ClanEmblem() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_ClanId() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_ClanName() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_ClanTag() { }

	[CompilerGenerated]
	public IPrimitiveData<Boolean> get_IsDefender() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_PeriodIndex() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_StartOffsetIndex() { }

}

