namespace Game.Shared;

public class FindSectorCenterCommand : INetworkCommand, IEquatable<FindSectorCenterCommand>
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

	public FindSectorCenterCommand(SectorDescription Sector) { }

	[CompilerGenerated]
	protected FindSectorCenterCommand(FindSectorCenterCommand original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override FindSectorCenterCommand <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out SectorDescription Sector) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(FindSectorCenterCommand other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public SectorDescription get_Sector() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(FindSectorCenterCommand left, FindSectorCenterCommand right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(FindSectorCenterCommand left, FindSectorCenterCommand right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Sector(SectorDescription value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

