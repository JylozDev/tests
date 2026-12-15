namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"id", "equipIntentionAfterEquipDelayModel", "equipSlotsDelaysModel", "itemInHandsModel", "lastQuickSlotModel"})]
public class FinishEquipDelaySystem : System<ValueTuple`5<Int32, TakeInHandsIntentionOnEquipDelayEndsModel, EquipSlotsDelaysModel, ItemInHandsModel, LastQuickSlotModel>>
{
	private readonly Dictionary<Int32, BattleCharacterModel> _characters; //Field offset: 0x38

	public FinishEquipDelaySystem(WorldEntitiesModel worldEntitiesModel) { }

	protected virtual void Tick(ITick tick) { }

	private static bool TryGetEquipSlotWithFinishedDelay(EquipSlotsDelaysModel equipSlotsDelaysModel, long now, long nextTickTs, out EquipSlotDescription resultEquipSlotDescription) { }

}

