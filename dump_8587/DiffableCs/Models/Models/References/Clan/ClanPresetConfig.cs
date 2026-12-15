namespace Models.References.Clan;

[Nullable(0)]
[NullableContext(1)]
public class ClanPresetConfig : IEquatable<ClanPresetConfig>
{
	[CompilerGenerated]
	private readonly long <CreateClanCooldown>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly long <JoinClanCooldown>k__BackingField; //Field offset: 0x18

	public long CreateClanCooldown
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	public long JoinClanCooldown
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public ClanPresetConfig(long CreateClanCooldown, long JoinClanCooldown) { }

	[CompilerGenerated]
	protected ClanPresetConfig(ClanPresetConfig original) { }

	[CompilerGenerated]
	public override ClanPresetConfig <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out long CreateClanCooldown, out long JoinClanCooldown) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(ClanPresetConfig other) { }

	[CompilerGenerated]
	public long get_CreateClanCooldown() { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public long get_JoinClanCooldown() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(ClanPresetConfig left, ClanPresetConfig right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(ClanPresetConfig left, ClanPresetConfig right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_CreateClanCooldown(long value) { }

	[CompilerGenerated]
	public void set_JoinClanCooldown(long value) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}

