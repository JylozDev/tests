namespace Game.Global;

public class CommunitySystemRequirement : IEquatable<CommunitySystemRequirement>
{
	[CompilerGenerated]
	private readonly RealmSystemRequirement <Requirement>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly RealmRequirementView <View>k__BackingField; //Field offset: 0x18

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public RealmSystemRequirement Requirement
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public RealmRequirementView View
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public CommunitySystemRequirement(RealmSystemRequirement Requirement, RealmRequirementView View) { }

	[CompilerGenerated]
	protected CommunitySystemRequirement(CommunitySystemRequirement original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override CommunitySystemRequirement <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out RealmSystemRequirement Requirement, out RealmRequirementView View) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(CommunitySystemRequirement other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public RealmSystemRequirement get_Requirement() { }

	[CompilerGenerated]
	public RealmRequirementView get_View() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(CommunitySystemRequirement left, CommunitySystemRequirement right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(CommunitySystemRequirement left, CommunitySystemRequirement right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Requirement(RealmSystemRequirement value) { }

	[CompilerGenerated]
	public void set_View(RealmRequirementView value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

