namespace Game.Shared;

public class SwitchRealmCommand : INetworkCommand, IEquatable<SwitchRealmCommand>
{
	[CompilerGenerated]
	private readonly RealmEntry <DestinationRealm>k__BackingField; //Field offset: 0x10

	public RealmEntry DestinationRealm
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

	public SwitchRealmCommand(RealmEntry DestinationRealm) { }

	[CompilerGenerated]
	protected SwitchRealmCommand(SwitchRealmCommand original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override SwitchRealmCommand <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out RealmEntry DestinationRealm) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(SwitchRealmCommand other) { }

	[CompilerGenerated]
	public RealmEntry get_DestinationRealm() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(SwitchRealmCommand left, SwitchRealmCommand right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(SwitchRealmCommand left, SwitchRealmCommand right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_DestinationRealm(RealmEntry value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

