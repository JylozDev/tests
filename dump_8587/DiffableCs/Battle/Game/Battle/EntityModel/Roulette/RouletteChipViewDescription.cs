namespace Game.Battle.EntityModel.Roulette;

public class RouletteChipViewDescription : IIdentified, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<RouletteChipDescription> <Identified>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <CountLabel>k__BackingField; //Field offset: 0x18
	[SerializeField]
	private AssetReference _view; //Field offset: 0x20
	[CompilerGenerated]
	private PooledLoadedComponentContent<ChipView> <View>k__BackingField; //Field offset: 0x28

	public private LocalizedString CountLabel
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public override string Id
	{
		 get { } //Length: 61
	}

	public private IdentifiedProperty<RouletteChipDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PooledLoadedComponentContent<ChipView> View
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public RouletteChipViewDescription() { }

	[CompilerGenerated]
	public LocalizedString get_CountLabel() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<RouletteChipDescription> get_Identified() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ChipView> get_View() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_CountLabel(LocalizedString value) { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<RouletteChipDescription> value) { }

	[CompilerGenerated]
	private void set_View(PooledLoadedComponentContent<ChipView> value) { }

}

