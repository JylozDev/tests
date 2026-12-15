namespace Game.Global.SettingsDialog;

public class ControlBindingsListUpdater : UpdaterPoolItem, IUpdater
{
	private readonly List<IDisposableContent`1<ControlBindingCellView>> _cells; //Field offset: 0x20
	private readonly List<Int32> _placedItemIndices; //Field offset: 0x28
	private readonly List<Single> _heights; //Field offset: 0x30
	private readonly List<Single> _offsets; //Field offset: 0x38
	private IReadOnlyList<ControlBindingListItem> _items; //Field offset: 0x40
	private ScrollRect _scrollRect; //Field offset: 0x48
	private ControlBindingsSectionView _sectionView; //Field offset: 0x50
	private IComponentInstantiateContent<ControlBindingCellView> _cellContent; //Field offset: 0x58
	private ControlBindingRowsViewModel _rowsViewModel; //Field offset: 0x60
	private float _minStep; //Field offset: 0x68

	public ControlBindingsListUpdater() { }

	private void CalculateLayout() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	private void FillCell(ControlBindingCellView cell, ControlBindingListItem item) { }

	private int FindFirstVisibleIndex(float scrolled) { }

	private void GenerateMissingCells() { }

	private float GetItemHeight(int index) { }

	private float GetScrolledIntoSection() { }

	public ControlBindingsListUpdater Init(IReadOnlyList<ControlBindingListItem> items, ScrollRect scrollRect, ControlBindingsSectionView sectionView, IComponentInstantiateContent<ControlBindingCellView> cellContent, ControlBindingRowsViewModel rowsViewModel) { }

	protected virtual void OnUpdate() { }

	private void PlaceCell(RectTransform cellTransform, int itemIndex) { }

	private void ResetPlacedItemIndices() { }

	private void SetSectionHeight() { }

}

