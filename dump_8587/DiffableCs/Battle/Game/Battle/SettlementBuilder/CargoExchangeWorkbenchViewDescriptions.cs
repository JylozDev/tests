namespace Game.Battle.SettlementBuilder;

public class CargoExchangeWorkbenchViewDescriptions : ViewDescriptions<CargoExchangeWorkbenchDescription, CargoExchangeWorkbenchViewDescription>, ILoadedContentScope
{
	[CompilerGenerated]
	[SerializeField]
	private Event <CargoPlacing>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private Event <CargoExchangeProcess>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private Event <CargoExchangingFinish>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[Header("Take Attention")]
	[SerializeField]
	private LocalizedString <TakeAttentionTitle>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private Text <TakeAttentionDescription>k__BackingField; //Field offset: 0x48
	[Header("Vfx")]
	[SerializeField]
	private AssetReference _exchangeVfx; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private GroupsOrderList <GroupsOrder>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private BuilderSlotViewDescription <AdditionalSlotUpgradeSlot>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private BuilderSlotViewDescription <SpeedupUpgradeSlot>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private PooledLoadedComponentContent<ParticleSystem> <ExchangeCargoParticles>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private ILoadedContent[] <Content>k__BackingField; //Field offset: 0x78

	public private BuilderSlotViewDescription AdditionalSlotUpgradeSlot
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event CargoExchangeProcess
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event CargoExchangingFinish
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event CargoPlacing
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private override ILoadedContent[] Content
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PooledLoadedComponentContent<ParticleSystem> ExchangeCargoParticles
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private GroupsOrderList GroupsOrder
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private BuilderSlotViewDescription SpeedupUpgradeSlot
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Text TakeAttentionDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString TakeAttentionTitle
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CargoExchangeWorkbenchViewDescriptions() { }

	protected virtual void AfterDeserialize() { }

	[CompilerGenerated]
	public BuilderSlotViewDescription get_AdditionalSlotUpgradeSlot() { }

	[CompilerGenerated]
	public Event get_CargoExchangeProcess() { }

	[CompilerGenerated]
	public Event get_CargoExchangingFinish() { }

	[CompilerGenerated]
	public Event get_CargoPlacing() { }

	[CompilerGenerated]
	public override ILoadedContent[] get_Content() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ParticleSystem> get_ExchangeCargoParticles() { }

	[CompilerGenerated]
	public GroupsOrderList get_GroupsOrder() { }

	[CompilerGenerated]
	public BuilderSlotViewDescription get_SpeedupUpgradeSlot() { }

	[CompilerGenerated]
	public Text get_TakeAttentionDescription() { }

	[CompilerGenerated]
	public LocalizedString get_TakeAttentionTitle() { }

	private void OnValidate() { }

	[CompilerGenerated]
	private void set_AdditionalSlotUpgradeSlot(BuilderSlotViewDescription value) { }

	[CompilerGenerated]
	private void set_CargoExchangeProcess(Event value) { }

	[CompilerGenerated]
	private void set_CargoExchangingFinish(Event value) { }

	[CompilerGenerated]
	private void set_CargoPlacing(Event value) { }

	[CompilerGenerated]
	private void set_Content(ILoadedContent[] value) { }

	[CompilerGenerated]
	private void set_ExchangeCargoParticles(PooledLoadedComponentContent<ParticleSystem> value) { }

	[CompilerGenerated]
	private void set_GroupsOrder(GroupsOrderList value) { }

	[CompilerGenerated]
	private void set_SpeedupUpgradeSlot(BuilderSlotViewDescription value) { }

	[CompilerGenerated]
	private void set_TakeAttentionDescription(Text value) { }

	[CompilerGenerated]
	private void set_TakeAttentionTitle(LocalizedString value) { }

}

