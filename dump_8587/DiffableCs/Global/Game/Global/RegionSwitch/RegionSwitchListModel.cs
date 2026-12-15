namespace Game.Global.RegionSwitch;

public class RegionSwitchListModel : ModalComponentModel, IEquatable<RegionSwitchListModel>
{
	[CompilerGenerated]
	private readonly RegionsInfoModel <Regions>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly RegionNamesViewDescription <NamesViewDescription>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly PingViewDescriptions <PingViewDescriptions>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly RegionSwitchStateModel <State>k__BackingField; //Field offset: 0x28

	[CompilerGenerated]
	[Nullable(1)]
	protected virtual Type EqualityContract
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 77
	}

	public RegionNamesViewDescription NamesViewDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public PingViewDescriptions PingViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public RegionsInfoModel Regions
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public RegionSwitchStateModel State
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public RegionSwitchListModel(RegionsInfoModel Regions, RegionNamesViewDescription NamesViewDescription, PingViewDescriptions PingViewDescriptions, RegionSwitchStateModel State) { }

	[CompilerGenerated]
	protected RegionSwitchListModel(RegionSwitchListModel original) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual ModalComponentModel <Clone>$() { }

	[CompilerGenerated]
	public void Deconstruct(out RegionsInfoModel Regions, out RegionNamesViewDescription NamesViewDescription, out PingViewDescriptions PingViewDescriptions, out RegionSwitchStateModel State) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(RegionSwitchListModel other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(ModalComponentModel other) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual Type get_EqualityContract() { }

	[CompilerGenerated]
	public RegionNamesViewDescription get_NamesViewDescription() { }

	[CompilerGenerated]
	public PingViewDescriptions get_PingViewDescriptions() { }

	[CompilerGenerated]
	public RegionsInfoModel get_Regions() { }

	[CompilerGenerated]
	public RegionSwitchStateModel get_State() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(RegionSwitchListModel left, RegionSwitchListModel right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(RegionSwitchListModel left, RegionSwitchListModel right) { }

	[CompilerGenerated]
	[NullableContext(1)]
	protected virtual bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public void set_NamesViewDescription(RegionNamesViewDescription value) { }

	[CompilerGenerated]
	public void set_PingViewDescriptions(PingViewDescriptions value) { }

	[CompilerGenerated]
	public void set_Regions(RegionsInfoModel value) { }

	[CompilerGenerated]
	public void set_State(RegionSwitchStateModel value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public virtual string ToString() { }

}

