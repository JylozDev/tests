namespace Game.Shared;

public class SwitchRegionCommand : INetworkCommand, IEquatable<SwitchRegionCommand>
{
	[CompilerGenerated]
	private readonly RegionClusterDescription <Region>k__BackingField; //Field offset: 0x10

	[CompilerGenerated]
	[Nullable(1)]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public RegionClusterDescription Region
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public SwitchRegionCommand(RegionClusterDescription Region) { }

	[CompilerGenerated]
	protected SwitchRegionCommand(SwitchRegionCommand original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public override SwitchRegionCommand <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out RegionClusterDescription Region) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(SwitchRegionCommand other) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	public RegionClusterDescription get_Region() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(SwitchRegionCommand left, SwitchRegionCommand right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(SwitchRegionCommand left, SwitchRegionCommand right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_Region(RegionClusterDescription value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

