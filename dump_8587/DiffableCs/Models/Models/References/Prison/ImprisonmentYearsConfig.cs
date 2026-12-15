namespace Models.References.Prison;

[BinarySerializable]
public class ImprisonmentYearsConfig
{
	[CompilerGenerated]
	private readonly int <StartValue>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <MaxValue>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly int <PrisonEscapeYears>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <DocumentForgeryYears>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly int <RealmAssetsBaseYears>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <RealmAssetsValueForYear>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly int <MaxRealmAssetsYears>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly int <MaxTotalYearsPerRealm>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly ExpiringResourceDescription <DailyLimit>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly int <TotalLimit>k__BackingField; //Field offset: 0x38

	public ExpiringResourceDescription DailyLimit
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int DocumentForgeryYears
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int MaxRealmAssetsYears
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int MaxTotalYearsPerRealm
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int MaxValue
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int PrisonEscapeYears
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int RealmAssetsBaseYears
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int RealmAssetsValueForYear
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int StartValue
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public int TotalLimit
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public ImprisonmentYearsConfig(int startValue, int maxValue, int prisonEscapeYears, int documentForgeryYears, int realmAssetsBaseYears, int realmAssetsValueForYear, int maxRealmAssetsYears, int maxTotalYearsPerRealm, ExpiringResourceDescription dailyLimit, int totalLimit) { }

	[CompilerGenerated]
	public ExpiringResourceDescription get_DailyLimit() { }

	[CompilerGenerated]
	public int get_DocumentForgeryYears() { }

	[CompilerGenerated]
	public int get_MaxRealmAssetsYears() { }

	[CompilerGenerated]
	public int get_MaxTotalYearsPerRealm() { }

	[CompilerGenerated]
	public int get_MaxValue() { }

	[CompilerGenerated]
	public int get_PrisonEscapeYears() { }

	[CompilerGenerated]
	public int get_RealmAssetsBaseYears() { }

	[CompilerGenerated]
	public int get_RealmAssetsValueForYear() { }

	[CompilerGenerated]
	public int get_StartValue() { }

	[CompilerGenerated]
	public int get_TotalLimit() { }

}

