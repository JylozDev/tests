namespace Models.Models.CollectionTableSlot;

public class CollectionTableSlotModel
{
	private readonly CollectionTableSlotDescription _collectionTableSlotDescription; //Field offset: 0x10
	private readonly CollectionTableSlotData _data; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IPrimitiveModel<Int64> <RefreshCooldownEndTs>k__BackingField; //Field offset: 0x20

	public CollectionDescription Collection
	{
		 get { } //Length: 88
	}

	public IPrimitiveModel<Int64> RefreshCooldownEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CollectionTableSlotModel(CollectionTableSlotDescription collectionTableSlotDescription, CollectionTableSlotData data) { }

	public void AddItem(CollectionItemSlotDescription itemSlotDescription, int count) { }

	public void BackupCollectionTableSlot(CollectionSlotData collectionDescriptionBackupModel) { }

	public bool CanPackCollection() { }

	public void ClearCollectionSlot() { }

	public void ClearItems() { }

	public CollectionDescription get_Collection() { }

	[CompilerGenerated]
	public IPrimitiveModel<Int64> get_RefreshCooldownEndTs() { }

	public int GetItemCount(CollectionItemSlotDescription itemSlotDescription) { }

	public CollectionDescription GetNextCollection() { }

	public void RestoreCollectionTableSlot(CollectionSlotData collectionDescriptionBackupModel) { }

	public void SetCollection(CollectionDescription collectionDescription) { }

	public void SetLastSelectedCollection(CollectionDescription collectionDescription) { }

}

