namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"id", "selectedSlotModel", "slots", "selectSlotRequest", "itemActionProcess", "lastQuickSlotModel", "role", "selectNotEmptyQuickSlotEvent", "characterInterruptModel", "equipSlotsDelays", "takeInHandsIntentionOnEquipDelayEnds", null, null, null, null})]
public class QuickSlotAutoSelectSystem : System<ValueTuple`8<Int32, SelectedQuickSlotModel, QuickSlotsModel, RequestModel`1<QuickSlotDescription>, ItemActionProcessModel, LastQuickSlotModel, IPrimitiveModel`1<PlayerRoleDescription>, ValueTuple`4<IEventModel, CharacterInterruptModel, EquipSlotsDelaysModel, TakeInHandsIntentionOnEquipDelayEndsModel>>>
{
	private readonly IWorldInterruptModel _worldInterruptModel; //Field offset: 0x38
	private readonly Dictionary<Int32, BattleCharacterModel> _battleCharacters; //Field offset: 0x40

	public QuickSlotAutoSelectSystem(WorldEntitiesModel worldEntitiesModel, IWorldInterruptModel worldInterruptModel) { }

	private bool IsQuickSlotAvailableToSelect(long now, QuickSlotDescription quickSlotDescription, QuickSlotsModel slotsModel, EquipSlotsDelaysModel equipSlotsDelays) { }

	private static bool IsQuickSlotHasItem(QuickSlotDescription quickSlotDescription, QuickSlotsModel slotsModel) { }

	protected virtual void Tick(ITick tick) { }

	private bool TryGetAvailableQuickSlotToSelect(long now, QuickSlotsModel slots, EquipSlotsDelaysModel equipSlotsDelays, out QuickSlotDescription slot) { }

	private bool TryGetQuickSlotToSet(long now, QuickSlotDescription currentSlot, LastQuickSlotModel lastQuickSlotModel, QuickSlotsModel slots, EquipSlotsDelaysModel equipSlotsDelays, SelectedQuickSlotModel selectedSlotModel, out QuickSlotDescription newSlot, out bool setTakeInHandsIntentionOnEquipDelayEnds) { }

}

