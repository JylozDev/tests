namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"id", "request", "quickSlots", "selectedQuickSlotModel", "quickSlotSelectProgress", "itemInHandsModel", "cargoModel", "weaponSkinsModel", "equipSlotsModel", "currentWeaponSkin", null, null, null})]
public class SelectQuickSlotSystem : System<ValueTuple`8<Int32, RequestModel`1<QuickSlotDescription>, QuickSlotsModel, SelectedQuickSlotModel, QuickSlotSelectProgressModel, ItemInHandsModel, CharacterCargoModel, ValueTuple`3<WeaponSkinsModel, IEquipSlotsModel, IPrimitiveModel`1<WeaponSkinDescription>>>>
{
	private readonly IDropCargoModel _dropCargoModel; //Field offset: 0x38

	public SelectQuickSlotSystem(IDropCargoModel dropCargoModel) { }

	private InventoryItemDescription GetSlotItem(QuickSlotDescription slot, QuickSlotsModel quickSlots) { }

	private long GetTakeInTime(InventoryItemDescription item) { }

	private WeaponSkinDescription GetWeaponSkin(QuickSlotDescription slot, WeaponSkinsModel weaponSkinsModel, IEquipSlotsModel equipSlotsModel) { }

	protected virtual void Tick(ITick tick) { }

}

