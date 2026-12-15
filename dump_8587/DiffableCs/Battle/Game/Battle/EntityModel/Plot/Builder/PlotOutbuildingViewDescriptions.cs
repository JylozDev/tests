namespace Game.Battle.EntityModel.Plot.Builder;

public class PlotOutbuildingViewDescriptions : ViewDescriptions<OutbuildingDescription, PlotOutbuildingViewDescription>
{
	[SerializeField]
	private List<MethLaboratoryViewDescription> _smokeVfxList; //Field offset: 0x28
	private readonly Dictionary<String, MethLaboratoryViewDescription> _smokeVfxDict; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <BuilderName>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private GroupsOrderList <GroupsOrder>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private BuilderSlotViewDescription <FirstAidCabinetsSlot>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private BuilderSlotViewDescription <CargoProductionWorkbenchesSlot>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private BuilderSlotViewDescription <StoragesSlot>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private BuilderSlotViewDescription <ShelvesSlot>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private BuilderSlotViewDescription <CollectionTableSlot>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[SerializeField]
	private CargoChargeWorkbenchTypeViewDescriptions <CargoChargeWorkbenchTypeViewDescriptions>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[SerializeField]
	private CargoWorkbenchTypeViewDescriptions <CargoWorkbenchTypeViewDescriptions>k__BackingField; //Field offset: 0x78

	public private LocalizedString BuilderName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CargoChargeWorkbenchTypeViewDescriptions CargoChargeWorkbenchTypeViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private BuilderSlotViewDescription CargoProductionWorkbenchesSlot
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CargoWorkbenchTypeViewDescriptions CargoWorkbenchTypeViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private BuilderSlotViewDescription CollectionTableSlot
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private BuilderSlotViewDescription FirstAidCabinetsSlot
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

	public private BuilderSlotViewDescription ShelvesSlot
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private BuilderSlotViewDescription StoragesSlot
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public PlotOutbuildingViewDescriptions() { }

	protected virtual void AfterDeserialize() { }

	[CompilerGenerated]
	public LocalizedString get_BuilderName() { }

	[CompilerGenerated]
	public CargoChargeWorkbenchTypeViewDescriptions get_CargoChargeWorkbenchTypeViewDescriptions() { }

	[CompilerGenerated]
	public BuilderSlotViewDescription get_CargoProductionWorkbenchesSlot() { }

	[CompilerGenerated]
	public CargoWorkbenchTypeViewDescriptions get_CargoWorkbenchTypeViewDescriptions() { }

	[CompilerGenerated]
	public BuilderSlotViewDescription get_CollectionTableSlot() { }

	[CompilerGenerated]
	public BuilderSlotViewDescription get_FirstAidCabinetsSlot() { }

	[CompilerGenerated]
	public GroupsOrderList get_GroupsOrder() { }

	[CompilerGenerated]
	public BuilderSlotViewDescription get_ShelvesSlot() { }

	[CompilerGenerated]
	public BuilderSlotViewDescription get_StoragesSlot() { }

	public MethLaboratoryViewDescription GetMethLabViewDescription(CargoProductionWorkbenchRecipeDescription description) { }

	private void OnValidate() { }

	[CompilerGenerated]
	private void set_BuilderName(LocalizedString value) { }

	[CompilerGenerated]
	private void set_CargoChargeWorkbenchTypeViewDescriptions(CargoChargeWorkbenchTypeViewDescriptions value) { }

	[CompilerGenerated]
	private void set_CargoProductionWorkbenchesSlot(BuilderSlotViewDescription value) { }

	[CompilerGenerated]
	private void set_CargoWorkbenchTypeViewDescriptions(CargoWorkbenchTypeViewDescriptions value) { }

	[CompilerGenerated]
	private void set_CollectionTableSlot(BuilderSlotViewDescription value) { }

	[CompilerGenerated]
	private void set_FirstAidCabinetsSlot(BuilderSlotViewDescription value) { }

	[CompilerGenerated]
	private void set_GroupsOrder(GroupsOrderList value) { }

	[CompilerGenerated]
	private void set_ShelvesSlot(BuilderSlotViewDescription value) { }

	[CompilerGenerated]
	private void set_StoragesSlot(BuilderSlotViewDescription value) { }

}

