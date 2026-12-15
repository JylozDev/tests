namespace Game.Battle.VehicleModules;

public class VehicleUpgradesDialogView : MonoBehaviour
{
	private CarUpgradeDialogSlotView[] _lastSelectedSlots; //Field offset: 0x20
	private readonly Dictionary<CarUpgradeType, Int32> _counter; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private InventoryDialogHeaderView <Header>k__BackingField; //Field offset: 0x30
	[SerializeField]
	private CarUpgradeDialogSlotView[] _hoodSlots; //Field offset: 0x38
	[SerializeField]
	private CarUpgradeDialogSlotView[] _undercarriageSlots; //Field offset: 0x40
	[SerializeField]
	private CarUpgradeDialogSlotView[] _trunkSlots; //Field offset: 0x48
	[SerializeField]
	private GameObject _hoodContainer; //Field offset: 0x50
	[SerializeField]
	private GameObject _undercarriageContainer; //Field offset: 0x58
	[SerializeField]
	private GameObject _trunkContainer; //Field offset: 0x60
	[SerializeField]
	private GameObject _trunkItemsContainer; //Field offset: 0x68
	[SerializeField]
	private GameObject _trunkCargoContainer; //Field offset: 0x70

	public private InventoryDialogHeaderView Header
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public VehicleUpgradesDialogView() { }

	[CompilerGenerated]
	public InventoryDialogHeaderView get_Header() { }

	public CarUpgradeDialogSlotView[] GetSlotsByHolder(CarUpgradesHolderTypeDescription holderType) { }

	[CompilerGenerated]
	private void set_Header(InventoryDialogHeaderView value) { }

	public void SwitchHolders(CarUpgradesHolderTypeDescription holderType) { }

	private void UpdateSlotIndex(CarUpgradeDialogSlotView[] slots) { }

	public void UpdateSlots(CarUpgradesHolderTypeDescription holderType, int inventoryUpgradeSlotsCount, int cargoInventoryUpgradesSlotsCount) { }

}

