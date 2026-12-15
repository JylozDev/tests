namespace Models.ReferencesProject.Descriptions.ClanBattle;

public class ClanBattleTiersPhaseTimesPreset : IEquatable<ClanBattleTiersPhaseTimesPreset>
{
	[CompilerGenerated]
	private readonly ClanBattlePhaseTimesConfig <Tier1>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly ClanBattlePhaseTimesConfig <Tier2>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly ClanBattlePhaseTimesConfig <Tier3>k__BackingField; //Field offset: 0x20

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public ClanBattlePhaseTimesConfig Tier1
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ClanBattlePhaseTimesConfig Tier2
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ClanBattlePhaseTimesConfig Tier3
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ClanBattleTiersPhaseTimesPreset(ClanBattlePhaseTimesConfig Tier1, ClanBattlePhaseTimesConfig Tier2, ClanBattlePhaseTimesConfig Tier3) { }

	[CompilerGenerated]
	protected ClanBattleTiersPhaseTimesPreset(ClanBattleTiersPhaseTimesPreset original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override ClanBattleTiersPhaseTimesPreset <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out ClanBattlePhaseTimesConfig Tier1, out ClanBattlePhaseTimesConfig Tier2, out ClanBattlePhaseTimesConfig Tier3) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(ClanBattleTiersPhaseTimesPreset other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public ClanBattlePhaseTimesConfig get_Tier1() { }

	[CompilerGenerated]
	public ClanBattlePhaseTimesConfig get_Tier2() { }

	[CompilerGenerated]
	public ClanBattlePhaseTimesConfig get_Tier3() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(ClanBattleTiersPhaseTimesPreset left, ClanBattleTiersPhaseTimesPreset right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(ClanBattleTiersPhaseTimesPreset left, ClanBattleTiersPhaseTimesPreset right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Tier1(ClanBattlePhaseTimesConfig value) { }

	[CompilerGenerated]
	public void set_Tier2(ClanBattlePhaseTimesConfig value) { }

	[CompilerGenerated]
	public void set_Tier3(ClanBattlePhaseTimesConfig value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

