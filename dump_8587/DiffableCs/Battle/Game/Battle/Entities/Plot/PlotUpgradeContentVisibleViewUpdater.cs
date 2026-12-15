namespace Game.Battle.Entities.Plot;

public class PlotUpgradeContentVisibleViewUpdater : UpdaterPoolItem, IUpdater
{
	private Func<Boolean> _isActiveFunc; //Field offset: 0x20
	private EnumStateElement<PlotUpgradeContentState> _state; //Field offset: 0x28
	private bool _isActive; //Field offset: 0x30

	public PlotUpgradeContentVisibleViewUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public PlotUpgradeContentVisibleViewUpdater Init(EnumStateElement<PlotUpgradeContentState> state, Func<Boolean> isActiveFunc) { }

	protected virtual void OnUpdate() { }

}

