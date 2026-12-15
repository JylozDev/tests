namespace Game.Global;

public class CommunityCard : IEquatable<CommunityCard>
{
	[CompilerGenerated]
	private readonly RealmTypeDescription <RealmType>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly CommunityCardViews <Views>k__BackingField; //Field offset: 0x18

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public RealmTypeDescription RealmType
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public CommunityCardViews Views
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public CommunityCard(RealmTypeDescription RealmType, CommunityCardViews Views) { }

	[CompilerGenerated]
	protected CommunityCard(CommunityCard original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override CommunityCard <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out RealmTypeDescription RealmType, out CommunityCardViews Views) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(CommunityCard other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public RealmTypeDescription get_RealmType() { }

	[CompilerGenerated]
	public CommunityCardViews get_Views() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(CommunityCard left, CommunityCard right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(CommunityCard left, CommunityCard right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_RealmType(RealmTypeDescription value) { }

	[CompilerGenerated]
	public void set_Views(CommunityCardViews value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

