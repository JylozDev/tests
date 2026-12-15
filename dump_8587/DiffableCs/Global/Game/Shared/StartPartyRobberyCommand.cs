namespace Game.Shared;

public class StartPartyRobberyCommand : INetworkCommand, IEquatable<StartPartyRobberyCommand>
{
	[CompilerGenerated]
	private readonly LocationDescription <Description>k__BackingField; //Field offset: 0x10

	public LocationDescription Description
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

	public StartPartyRobberyCommand(LocationDescription Description) { }

	[CompilerGenerated]
	protected StartPartyRobberyCommand(StartPartyRobberyCommand original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override StartPartyRobberyCommand <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out LocationDescription Description) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(StartPartyRobberyCommand other) { }

	[CompilerGenerated]
	public LocationDescription get_Description() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(StartPartyRobberyCommand left, StartPartyRobberyCommand right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(StartPartyRobberyCommand left, StartPartyRobberyCommand right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Description(LocationDescription value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

