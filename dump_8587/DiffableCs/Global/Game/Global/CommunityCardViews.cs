namespace Game.Global;

public class CommunityCardViews : IEquatable<CommunityCardViews>
{
	[CompilerGenerated]
	private readonly CommunityCardView <Card>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly List<RealmRequirementView> <Requirements>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly List<CommunitySystemRequirement> <SystemRequirements>k__BackingField; //Field offset: 0x20

	public CommunityCardView Card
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

	public List<RealmRequirementView> Requirements
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public List<CommunitySystemRequirement> SystemRequirements
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public CommunityCardViews(CommunityCardView Card, List<RealmRequirementView> Requirements, List<CommunitySystemRequirement> SystemRequirements) { }

	[CompilerGenerated]
	protected CommunityCardViews(CommunityCardViews original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override CommunityCardViews <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out CommunityCardView Card, out List<RealmRequirementView>& Requirements, out List<CommunitySystemRequirement>& SystemRequirements) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(CommunityCardViews other) { }

	[CompilerGenerated]
	public CommunityCardView get_Card() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public List<RealmRequirementView> get_Requirements() { }

	[CompilerGenerated]
	public List<CommunitySystemRequirement> get_SystemRequirements() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(CommunityCardViews left, CommunityCardViews right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(CommunityCardViews left, CommunityCardViews right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Card(CommunityCardView value) { }

	[CompilerGenerated]
	public void set_Requirements(List<RealmRequirementView> value) { }

	[CompilerGenerated]
	public void set_SystemRequirements(List<CommunitySystemRequirement> value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

