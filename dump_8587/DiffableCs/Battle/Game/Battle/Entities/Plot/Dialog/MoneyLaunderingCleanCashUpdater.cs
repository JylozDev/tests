namespace Game.Battle.Entities.Plot.Dialog;

public class MoneyLaunderingCleanCashUpdater : UpdaterPoolItem, IUpdater
{
	private readonly HashSet<IDisposableContent`1<ResourcePopupView>> _contents; //Field offset: 0x20
	private readonly List<IDisposableContent`1<ResourcePopupView>> _removed; //Field offset: 0x28
	private MoneyView _view; //Field offset: 0x30
	private CoinsModel _coinsModel; //Field offset: 0x38
	private RectTransform _parent; //Field offset: 0x40
	private IComponentInstantiateContent<ResourcePopupView> _popupContent; //Field offset: 0x48
	private bool _wasInit; //Field offset: 0x50
	private int _currentValue; //Field offset: 0x54

	public MoneyLaunderingCleanCashUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public MoneyLaunderingCleanCashUpdater Init(CoinsModel coinsModel, MoneyView view, IComponentInstantiateContent<ResourcePopupView> popupContent) { }

	protected virtual void OnUpdate() { }

	private void Play(Money money) { }

	private void UpdatePopups() { }

}

