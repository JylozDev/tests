namespace Models.References.Realm;

[BinarySerializable]
public class RealmTiersConfig
{
	[CompilerGenerated]
	private readonly Func<TierDescription> <Tier1Func>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Func<TierDescription> <Tier2Func>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Func<TierDescription> <Tier3Func>k__BackingField; //Field offset: 0x20

	public TierDescription Tier1
	{
		 get { } //Length: 37
	}

	public Func<TierDescription> Tier1Func
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TierDescription Tier2
	{
		 get { } //Length: 37
	}

	public Func<TierDescription> Tier2Func
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TierDescription Tier3
	{
		 get { } //Length: 37
	}

	public Func<TierDescription> Tier3Func
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public RealmTiersConfig(Func<TierDescription> tier1Func, Func<TierDescription> tier2Func, Func<TierDescription> tier3Func) { }

	public TierDescription get_Tier1() { }

	[CompilerGenerated]
	public Func<TierDescription> get_Tier1Func() { }

	public TierDescription get_Tier2() { }

	[CompilerGenerated]
	public Func<TierDescription> get_Tier2Func() { }

	public TierDescription get_Tier3() { }

	[CompilerGenerated]
	public Func<TierDescription> get_Tier3Func() { }

}

