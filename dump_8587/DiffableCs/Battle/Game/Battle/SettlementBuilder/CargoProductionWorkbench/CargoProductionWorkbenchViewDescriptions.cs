namespace Game.Battle.SettlementBuilder.CargoProductionWorkbench;

public class CargoProductionWorkbenchViewDescriptions : ViewDescriptions<CargoProductionWorkbenchDescription, CargoProductionWorkbenchViewDescription>
{
	[CompilerGenerated]
	[SerializeField]
	private Event <CargoProcess>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[Header("Take Attention")]
	[SerializeField]
	private LocalizedString <TakeAttentionTitle>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private Text <TakeAttentionDescription>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private GroupsOrderList <GroupsOrder>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private CargoProductionWorkbenchResultWeightsUpgradeSlotTypeViewDescriptions <ResultWeightsUpgradeSlotTypeViewDescriptions>k__BackingField; //Field offset: 0x48

	public private Event CargoProcess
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

	public private CargoProductionWorkbenchResultWeightsUpgradeSlotTypeViewDescriptions ResultWeightsUpgradeSlotTypeViewDescriptions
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

	public CargoProductionWorkbenchViewDescriptions() { }

	[CompilerGenerated]
	public Event get_CargoProcess() { }

	[CompilerGenerated]
	public GroupsOrderList get_GroupsOrder() { }

	[CompilerGenerated]
	public CargoProductionWorkbenchResultWeightsUpgradeSlotTypeViewDescriptions get_ResultWeightsUpgradeSlotTypeViewDescriptions() { }

	[CompilerGenerated]
	public Text get_TakeAttentionDescription() { }

	[CompilerGenerated]
	public LocalizedString get_TakeAttentionTitle() { }

	private void OnValidate() { }

	[CompilerGenerated]
	private void set_CargoProcess(Event value) { }

	[CompilerGenerated]
	private void set_GroupsOrder(GroupsOrderList value) { }

	[CompilerGenerated]
	private void set_ResultWeightsUpgradeSlotTypeViewDescriptions(CargoProductionWorkbenchResultWeightsUpgradeSlotTypeViewDescriptions value) { }

	[CompilerGenerated]
	private void set_TakeAttentionDescription(Text value) { }

	[CompilerGenerated]
	private void set_TakeAttentionTitle(LocalizedString value) { }

}

