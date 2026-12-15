namespace Game.Global;

public class RealmSystemRequirement : IEquatable<RealmSystemRequirement>
{
	[CompilerGenerated]
	private readonly AntiCheatCommonClientSystemConfig <Flag>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Text <Text>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <HelpUrl>k__BackingField; //Field offset: 0x20

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public AntiCheatCommonClientSystemConfig Flag
	{
		[CompilerGenerated]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public string HelpUrl
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Text Text
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public RealmSystemRequirement(AntiCheatCommonClientSystemConfig Flag, Text Text, string HelpUrl) { }

	[CompilerGenerated]
	protected RealmSystemRequirement(RealmSystemRequirement original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override RealmSystemRequirement <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out AntiCheatCommonClientSystemConfig Flag, out Text Text, out string HelpUrl) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(RealmSystemRequirement other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public AntiCheatCommonClientSystemConfig get_Flag() { }

	[CompilerGenerated]
	public string get_HelpUrl() { }

	[CompilerGenerated]
	public Text get_Text() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(RealmSystemRequirement left, RealmSystemRequirement right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(RealmSystemRequirement left, RealmSystemRequirement right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Flag(AntiCheatCommonClientSystemConfig value) { }

	[CompilerGenerated]
	public void set_HelpUrl(string value) { }

	[CompilerGenerated]
	public void set_Text(Text value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

