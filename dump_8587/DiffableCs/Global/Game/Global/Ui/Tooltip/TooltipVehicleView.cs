namespace Game.Global.UI.Tooltip;

public class TooltipVehicleView : MonoBehaviour
{
	internal enum VehiclePart : int
	{
		Fwd = 0,
		Rwd = 1,
		Awd = 2,
		Hood = 3,
		Trunk = 4,
		Undercarriage = 5,
	}

	[Header("Horizontal Characteristics")]
	[SerializeField]
	private GameObject _characteristicContentHorizontal; //Field offset: 0x20
	[SerializeField]
	private TextLabel<Int32> _cargoCountHorizontal; //Field offset: 0x28
	[SerializeField]
	private TextLabel<Int32> _inventoryCellCountHorizontal; //Field offset: 0x30
	[SerializeField]
	private GameObject _cargoHorizontalContainer; //Field offset: 0x38
	[SerializeField]
	private GameObject _inventoryHorizontalContainer; //Field offset: 0x40
	[Header("Vertical Characteristics")]
	[SerializeField]
	private GameObject _characteristicContentVertical; //Field offset: 0x48
	[SerializeField]
	private TextLabel<Int32, Int32> _cargoCountVertical; //Field offset: 0x50
	[SerializeField]
	private TextLabel<Int32, Int32> _inventoryCellCountVertical; //Field offset: 0x58
	[SerializeField]
	private TextLabel<Int32, Int32> _seatCountVertical; //Field offset: 0x60
	[SerializeField]
	private GameObject _cargoVerticalContainer; //Field offset: 0x68
	[SerializeField]
	private GameObject _inventoryVerticalContainer; //Field offset: 0x70
	[SerializeField]
	private GameObject _seatVerticalContainer; //Field offset: 0x78
	[SerializeField]
	private GameObject[] _cargoModules; //Field offset: 0x80
	[SerializeField]
	private GameObject[] _inventoryModules; //Field offset: 0x88
	[Header("Other")]
	[SerializeField]
	public EnumStateElement<VehiclePart> _wheelDrive; //Field offset: 0x90
	[SerializeField]
	private GameObject _panel; //Field offset: 0x98
	[SerializeField]
	private GameObject _maxSpeed; //Field offset: 0xA0
	[SerializeField]
	private GameObject _characteristic; //Field offset: 0xA8
	[SerializeField]
	private CharacteristicBarView _speedBar; //Field offset: 0xB0
	[SerializeField]
	private CharacteristicBarView _handlingBar; //Field offset: 0xB8
	[SerializeField]
	private CharacteristicBarView _accelerationBar; //Field offset: 0xC0

	public TooltipVehicleView() { }

	public void Hide() { }

	public void HideWheelDrive() { }

	public void Show(float speed, float handling, float acceleration) { }

	public void ShowDrive(WheelDrive wheelDrive) { }

	public void ShowDrive(VehiclePart vehiclePart) { }

	private void ShowHorizontalStats(int cargo, int inventory) { }

	public void ShowStats(VehicleCharacteristicTooltipData characteristics) { }

	private void ShowVerticalStats(int cargo, int maxCargo, int inventory, int maxInventory, int seats, int maxSeats, int cargoModules, int inventoryModules) { }

}

