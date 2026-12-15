namespace Game.Battle.EntityModel.StorageBox;

public class StorageBoxAnimationUpdater : IUpdater
{
	private readonly StorageBoxView _storageBoxView; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly int _inventoryEntityId; //Field offset: 0x20

	public StorageBoxAnimationUpdater(StorageBoxView storageBoxView, IBattleEntitiesModel battleEntitiesModel, int InventoryEntityId) { }

	private bool IsStorageBoxOpened(int id) { }

	public override void Update() { }

}

