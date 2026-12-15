namespace Game.Battle.PlotLoot.Dialog;

public class PlotLootPaginatorUpdater : UpdaterPoolItem, IUpdater
{
	private PlotLootDialogModel _model; //Field offset: 0x20
	private GlobalUISoundModel _uiSoundModel; //Field offset: 0x28
	private PaginatorView _view; //Field offset: 0x30
	private IComponentInstantiateContent<PageIndicatorView> _pageIndicatorInstantiateContent; //Field offset: 0x38
	private int _currentTab; //Field offset: 0x40
	private int _totalPages; //Field offset: 0x44
	private int _currentPage; //Field offset: 0x48
	private readonly List<IDisposableContent`1<PageIndicatorView>> _additionalIndicatorViews; //Field offset: 0x50

	public PlotLootPaginatorUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public PlotLootPaginatorUpdater Init(PlotLootDialogModel model, GlobalUISoundModel uiSoundModel, PaginatorView view, IComponentInstantiateContent<PageIndicatorView> pageIndicatorInstantiateContent) { }

	protected virtual void OnUpdate() { }

	private void SelectPage(int currentPage, int totalPages, List<Int32> filledPages) { }

	private void TryCreateAdditionalIndicators(int totalPages) { }

}

