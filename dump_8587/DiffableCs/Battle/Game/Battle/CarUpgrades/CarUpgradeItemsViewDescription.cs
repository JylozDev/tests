namespace Game.Battle.CarUpgrades;

public class CarUpgradeItemsViewDescription : ScriptableObject
{
	[SerializeField]
	private EcuCarUpgradeViewDescription _ecuCarUpgradeViewDescription; //Field offset: 0x18
	[SerializeField]
	private EngineCoolingCarUpgradeViewDescription _engineCoolingCarUpgradeViewDescription; //Field offset: 0x20
	[SerializeField]
	private PoliceRadioCarUpgradeViewDescription _policeRadioCarUpgradeViewDescription; //Field offset: 0x28
	[SerializeField]
	private SteeringRackCarUpgradeViewDescription _steeringRackCarUpgradeViewDescription; //Field offset: 0x30
	[SerializeField]
	private SuspensionCarUpgradeViewDescription _suspensionCarUpgradeViewDescription; //Field offset: 0x38
	[SerializeField]
	private TurbochargerCarUpgradeViewDescription _turbochargerCarUpgradeViewDescription; //Field offset: 0x40
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"rarity", "upgradeStat"})]
	private Dictionary<InventoryItemDescription, ValueTuple`2<CarUpgradeViewRarity, CarUpgradeViewProperty>> _dictionary; //Field offset: 0x48

	public CarUpgradeItemsViewDescription() { }

	public bool TryGetValue(InventoryItemDescription description, out CarUpgradeViewRarity rarity, out CarUpgradeViewProperty upgradeStat) { }

	private void TryInit() { }

}

