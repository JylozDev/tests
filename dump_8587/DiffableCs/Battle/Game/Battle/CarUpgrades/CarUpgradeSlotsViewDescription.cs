namespace Game.Battle.CarUpgrades;

[CreateAssetMenu(fileName = "CarUpgradeSlotsViewDescription", menuName = "ScriptableObjects/MiniTooltip/CarUpgradeSlotsViewDescription")]
[DefaultMember("Item")]
public class CarUpgradeSlotsViewDescription : ScriptableObject, ISerializationCallbackReceiver
{
	[SerializeField]
	private List<CarUpgradeSlotViewDescription> _list; //Field offset: 0x18
	private readonly Dictionary<CarUpgradeType, CarUpgradeSlotViewDescription> _dictionary; //Field offset: 0x20

	public CarUpgradeSlotViewDescription Item
	{
		 get { } //Length: 71
	}

	public CarUpgradeSlotsViewDescription() { }

	protected override void AfterDeserialize() { }

	public CarUpgradeSlotViewDescription get_Item(CarUpgradeType type) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

