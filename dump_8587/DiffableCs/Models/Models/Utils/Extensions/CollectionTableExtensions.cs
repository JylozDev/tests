namespace Models.Utils.Extensions;

public static class CollectionTableExtensions
{
	private static readonly Random _random; //Field offset: 0x0
	private static readonly HashSet<CollectionDescription> _lastSelectedCollections; //Field offset: 0x8
	private static readonly List<CollectionDescription> _actualCollections; //Field offset: 0x10

	private static CollectionTableExtensions() { }

	public static CollectionTableEntityIds BuildEntityIds(IEntityIdGenerator entityIdGenerator) { }

	public static LocationCollectionTableDescription BuildLocationDescription(CollectionTableDescription description, OrientedPoint slotPoint, CollectionTableEntityIds entityIds) { }

	public static int GetAssetsValue(ICollectionTableModel collectionTableModel) { }

	public static CollectionDescription GetNextCollection(CollectionTableSlotDescription collectionTableSlotDescription, CollectionTableSlotData data) { }

	public static bool HasLootInside(ICollectionTableModel collectionTableModel) { }

	private static bool HasSomethingInCollection(CollectionTableSlotModel slotModel) { }

	public static void InitCollectionTableDescriptions(ICollectionTableModel collectionTableModel) { }

	public static void InitCollectionTableSlotDescription(CollectionTableSlotModel collectionTableSlotModel) { }

	public static bool IsCollectionTableSlotAvailable(ICollectionTableModel collectionTableModel, CollectionTableSlotDescription slot) { }

	public static void SetLastSelectedCollection(CollectionTableSlotDescription collectionTableSlotDescription, CollectionTableSlotData data, CollectionDescription collectionDescription) { }

	public static void SetRandomCollection(CollectionTableSlotModel collectionSlotModel) { }

}

