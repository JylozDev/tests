namespace Game.Shared;

public class StartPartySettlementCommand : INetworkCommand, IEquatable<StartPartySettlementCommand>
{
	[CompilerGenerated]
	private readonly SectorDescription <Sector>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly SettlementDescription <Settlement>k__BackingField; //Field offset: 0x18

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public SectorDescription Sector
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public SettlementDescription Settlement
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public StartPartySettlementCommand(SectorDescription Sector, SettlementDescription Settlement) { }

	[CompilerGenerated]
	protected StartPartySettlementCommand(StartPartySettlementCommand original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override StartPartySettlementCommand <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out SectorDescription Sector, out SettlementDescription Settlement) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(StartPartySettlementCommand other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public SectorDescription get_Sector() { }

	[CompilerGenerated]
	public SettlementDescription get_Settlement() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(StartPartySettlementCommand left, StartPartySettlementCommand right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(StartPartySettlementCommand left, StartPartySettlementCommand right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Sector(SectorDescription value) { }

	[CompilerGenerated]
	public void set_Settlement(SettlementDescription value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

