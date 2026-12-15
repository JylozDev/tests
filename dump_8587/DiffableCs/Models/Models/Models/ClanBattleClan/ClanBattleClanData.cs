namespace Models.Models.ClanBattleClan;

public class ClanBattleClanData : IEquatable<ClanBattleClanData>
{
	[CompilerGenerated]
	private readonly string <Id>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <Name>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <Tag>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly ClanEmblemDescription <Emblem>k__BackingField; //Field offset: 0x28

	public ClanEmblemDescription Emblem
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public string Id
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string Tag
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public ClanBattleClanData(string Id, string Name, string Tag, ClanEmblemDescription Emblem) { }

	[CompilerGenerated]
	protected ClanBattleClanData(ClanBattleClanData original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override ClanBattleClanData <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out string Id, out string Name, out string Tag, out ClanEmblemDescription Emblem) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(ClanBattleClanData other) { }

	[CompilerGenerated]
	public ClanEmblemDescription get_Emblem() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public string get_Id() { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	public string get_Tag() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(ClanBattleClanData left, ClanBattleClanData right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(ClanBattleClanData left, ClanBattleClanData right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Emblem(ClanEmblemDescription value) { }

	[CompilerGenerated]
	public void set_Id(string value) { }

	[CompilerGenerated]
	public void set_Name(string value) { }

	[CompilerGenerated]
	public void set_Tag(string value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

