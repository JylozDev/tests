namespace Game.Battle.SettlementBuilder;

public class CargoChargeWorkbenchTypeViewDescription : IIdentified
{
	[HideInInspector]
	[SerializeField]
	private string _id; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<CargoChargeWorkbenchTypeDescription> <Identified>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private BuilderSlotViewDescription <SlotView>k__BackingField; //Field offset: 0x20

	public override string Id
	{
		 get { } //Length: 61
	}

	public private IdentifiedProperty<CargoChargeWorkbenchTypeDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private BuilderSlotViewDescription SlotView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CargoChargeWorkbenchTypeViewDescription() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<CargoChargeWorkbenchTypeDescription> get_Identified() { }

	[CompilerGenerated]
	public BuilderSlotViewDescription get_SlotView() { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<CargoChargeWorkbenchTypeDescription> value) { }

	[CompilerGenerated]
	private void set_SlotView(BuilderSlotViewDescription value) { }

}

