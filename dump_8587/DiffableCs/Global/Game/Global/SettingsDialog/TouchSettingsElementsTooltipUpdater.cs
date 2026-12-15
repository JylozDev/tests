namespace Game.Global.SettingsDialog;

public class TouchSettingsElementsTooltipUpdater : UpdaterPoolItem, IUpdater
{
	private SettingsDescriptionTooltipView _view; //Field offset: 0x20
	private RectTransform _scrollView; //Field offset: 0x28
	private InputActions _inputActions; //Field offset: 0x30
	private SettingsElementView[] _elementsView; //Field offset: 0x38
	private int _dragThreshold; //Field offset: 0x40
	private SettingsElementView _selectedElement; //Field offset: 0x48
	private Vector2 _pressedPosition; //Field offset: 0x50

	public TouchSettingsElementsTooltipUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public TouchSettingsElementsTooltipUpdater Init(SettingsDescriptionTooltipView view, RectTransform scrollView, InputActions inputActions) { }

	protected virtual void OnUpdate() { }

	public void SetElements(SettingsElementView[] elementsView) { }

}

