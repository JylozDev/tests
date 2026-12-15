namespace Game.Battle.Entities.Plot;

public struct UpgradeSlotContent
{
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<TDescription> <Slot>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<PlotUpgradeContentState> <State>k__BackingField; //Field offset: 0x0

	public private IdentifiedProperty<TDescription> Slot
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private EnumStateElement<PlotUpgradeContentState> State
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	[CompilerGenerated]
	[IsReadOnly]
	public IdentifiedProperty<TDescription> get_Slot() { }

	[CompilerGenerated]
	[IsReadOnly]
	public EnumStateElement<PlotUpgradeContentState> get_State() { }

	[CompilerGenerated]
	private void set_Slot(IdentifiedProperty<TDescription> value) { }

	[CompilerGenerated]
	private void set_State(EnumStateElement<PlotUpgradeContentState> value) { }

}

