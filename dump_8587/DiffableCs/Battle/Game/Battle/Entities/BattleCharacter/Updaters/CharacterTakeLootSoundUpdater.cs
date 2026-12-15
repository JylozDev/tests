namespace Game.Battle.Entities.BattleCharacter.Updaters;

public class CharacterTakeLootSoundUpdater : LODUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly ProlongedInteractionModel _prolongedInteractionModel; //Field offset: 0x20
	private readonly GameObject _soundEmitter; //Field offset: 0x28
	private readonly InventoryItemViewDescriptions _itemViewDescriptions; //Field offset: 0x30
	private readonly InventoryItemTypeViewDescriptions _itemTypeViewDescriptions; //Field offset: 0x38
	private long _ts; //Field offset: 0x40
	private int _entityId; //Field offset: 0x48

	public CharacterTakeLootSoundUpdater(IBattleEntitiesModel battleEntitiesModel, ProlongedInteractionModel prolongedInteractionModel, GameObject soundEmitter, InventoryItemViewDescriptions itemViewDescriptions, InventoryItemTypeViewDescriptions itemTypeViewDescriptions, IRegisterDisposable registerDisposable) { }

	protected virtual void InnerStart() { }

	protected virtual void InnerStop() { }

	protected virtual void InnerUpdate() { }

	private void PlayTakenItemSound(int entityId) { }

	private bool TryGetLootObject(int entityId, out ILootObjectModel lootObjectModel) { }

}

