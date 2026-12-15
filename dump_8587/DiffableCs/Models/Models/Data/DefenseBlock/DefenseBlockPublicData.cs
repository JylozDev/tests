namespace Models.Data.DefenseBlock;

public class DefenseBlockPublicData : CompositeData
{
	[CompilerGenerated]
	private readonly TimestampData <RaidLockTs>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly BoolData <IsRaided>k__BackingField; //Field offset: 0x28

	public BoolData IsRaided
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TimestampData RaidLockTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DefenseBlockPublicData() { }

	public DefenseBlockPublicData(TimestampData raidLockTs, BoolData isRaided) { }

	[CompilerGenerated]
	public BoolData get_IsRaided() { }

	[CompilerGenerated]
	public TimestampData get_RaidLockTs() { }

}

