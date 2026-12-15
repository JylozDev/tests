namespace Game.Shared;

public class StartPartySectorCenterCommand : INetworkCommand, IEquatable<StartPartySectorCenterCommand>
{
	[CompilerGenerated]
	private readonly SectorDescription <Sector>k__BackingField; //Field offset: 0x10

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

	public StartPartySectorCenterCommand(SectorDescription Sector) { }

	[CompilerGenerated]
	protected StartPartySectorCenterCommand(StartPartySectorCenterCommand original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override StartPartySectorCenterCommand <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out SectorDescription Sector) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(StartPartySectorCenterCommand other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public SectorDescription get_Sector() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(StartPartySectorCenterCommand left, StartPartySectorCenterCommand right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(StartPartySectorCenterCommand left, StartPartySectorCenterCommand right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Sector(SectorDescription value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

