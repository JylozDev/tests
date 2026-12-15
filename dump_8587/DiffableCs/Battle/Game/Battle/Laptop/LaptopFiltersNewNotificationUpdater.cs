namespace Game.Battle.Laptop;

public class LaptopFiltersNewNotificationUpdater : IUpdater
{
	private readonly NewAvailableItemsModel _availableItemsModel; //Field offset: 0x10
	private readonly LaptopDialogModel _dialogModel; //Field offset: 0x18
	private readonly LaptopDialogView _laptopDialogView; //Field offset: 0x20
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"filterIndex", "subFilterIndex"})]
	private readonly Dictionary<InventoryItemType, ValueTuple`2<Int32, Int32>> _itemTypeToFilters; //Field offset: 0x28
	private readonly Dictionary<Int32, Int32> _currentFilterCounts; //Field offset: 0x30
	private readonly Dictionary<Int32, Int32> _lastFilterCounts; //Field offset: 0x38
	private readonly Dictionary<Int32, Int32> _currentSubFilterCounts; //Field offset: 0x40
	private readonly Dictionary<Int32, Int32> _lastSubFilterCounts; //Field offset: 0x48

	public LaptopFiltersNewNotificationUpdater(PlayerEntityModel playerEntityModel, LaptopDialogModel dialogModel, LaptopDialogView laptopDialogView, LaptopViewDescriptions viewDescriptions) { }

	private void CacheFiltersState(Dictionary<Int32, Int32> source, Dictionary<Int32, Int32> destination) { }

	private static void HideIndicators(ChosenCompositeButtonView[] tabs) { }

	public override void Update() { }

	private void UpdateFilterViews(Dictionary<Int32, Int32> currentCounts, Dictionary<Int32, Int32> lastCounts, ChosenCompositeButtonView[] tabs) { }

	private void UpdateItemsCount() { }

}

