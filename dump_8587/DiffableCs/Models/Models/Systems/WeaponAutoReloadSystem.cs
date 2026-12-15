namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"weaponReloadEvent", "weapon", "weaponMagazine", "fire", "weaponReload", "reloadIntention", "aiming", "aimState", "sprint", "validationModel", "quickSlotSelectProgress", "itemActionProcess", "selectQuickSlotRequest", "inventory", "inventoryUseItem", "reloadParamsModel", "selectedQuickSlot", "equipSlotsModel", "meleeAttackModel", "emotionModel", "characterCargoModel", "prolongedInteractionModel", null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null, null})]
public class WeaponAutoReloadSystem : System<ValueTuple`8<IEventModel, IWeaponModel, WeaponMagazineModel, FireModel, WeaponReloadModel, IntentionModel, AimingModel, ValueTuple`8<AimStateModel, SprintModel, CharacterValidationModel, QuickSlotSelectProgressModel, ItemActionProcessModel, RequestModel`1<QuickSlotDescription>, IInventoryModel, ValueTuple`8<InventoryUseItemModel, ReloadParamsModel, SelectedQuickSlotModel, IEquipSlotsModel, MeleeAttackModel, EmotionModel, CharacterCargoModel, ValueTuple`1<ProlongedInteractionModel>>>>>
{

	public WeaponAutoReloadSystem() { }

	protected virtual void Tick(ITick tick) { }

}

