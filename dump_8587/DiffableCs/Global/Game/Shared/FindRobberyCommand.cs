namespace Game.Shared;

public class FindRobberyCommand : INetworkCommand, IEquatable<FindRobberyCommand>
{
	[CompilerGenerated]
	private readonly LocationDescription <Description>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly BattlePartyModeDescription <BattlePartyMode>k__BackingField; //Field offset: 0x18

	public BattlePartyModeDescription BattlePartyMode
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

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

	public FindRobberyCommand(LocationDescription Description, BattlePartyModeDescription BattlePartyMode) { }

	[CompilerGenerated]
	protected FindRobberyCommand(FindRobberyCommand original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override FindRobberyCommand <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out LocationDescription Description, out BattlePartyModeDescription BattlePartyMode) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(FindRobberyCommand other) { }

	[CompilerGenerated]
	public BattlePartyModeDescription get_BattlePartyMode() { }

	[CompilerGenerated]
	public LocationDescription get_Description() { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(FindRobberyCommand left, FindRobberyCommand right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(FindRobberyCommand left, FindRobberyCommand right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_BattlePartyMode(BattlePartyModeDescription value) { }

	[CompilerGenerated]
	public void set_Description(LocationDescription value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

