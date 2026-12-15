namespace Game.Battle.Inventory;

public class EquipsUiView : MonoBehaviour, ISerializationCallbackReceiver
{
	[SerializeField]
	private InventoryItemView _weaponFirstView; //Field offset: 0x20
	[SerializeField]
	private InventoryItemView _weaponSecondView; //Field offset: 0x28
	[SerializeField]
	private InventoryItemView _tacticalVestView; //Field offset: 0x30
	[SerializeField]
	private InventoryItemView _backpackView; //Field offset: 0x38
	[SerializeField]
	private InventoryItemView _beltView; //Field offset: 0x40
	[SerializeField]
	private DropAreaView _weaponFirstDropAreaView; //Field offset: 0x48
	[SerializeField]
	private DropAreaView _weaponSecondDropAreaView; //Field offset: 0x50
	[SerializeField]
	private DropAreaView _tacticalVestDropAreaView; //Field offset: 0x58
	[SerializeField]
	private DropAreaView _backpackDropAreaView; //Field offset: 0x60
	[SerializeField]
	private DropAreaView _beltDropAreaView; //Field offset: 0x68
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"view", "dropAreaView"})]
	private Dictionary<EquipSlotDescription, ValueTuple`2<InventoryItemView, DropAreaView>> _slots; //Field offset: 0x70

	public EquipsUiView() { }

	public DropAreaView GetDropAreaView(EquipSlotDescription description) { }

	public InventoryItemView GetView(EquipSlotDescription description) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}

