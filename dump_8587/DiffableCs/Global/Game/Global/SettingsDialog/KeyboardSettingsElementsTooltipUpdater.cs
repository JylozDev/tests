namespace Game.Global.SettingsDialog;

public class KeyboardSettingsElementsTooltipUpdater : UpdaterPoolItem, IUpdater
{
	private SettingsDescriptionTooltipView _view; //Field offset: 0x20
	private RectTransform _scrollView; //Field offset: 0x28
	private InputActions _inputActions; //Field offset: 0x30
	private SettingsElementView[] _elementsView; //Field offset: 0x38
	private SettingsElementView _hoverElement; //Field offset: 0x40

	public KeyboardSettingsElementsTooltipUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public KeyboardSettingsElementsTooltipUpdater Init(SettingsDescriptionTooltipView view, RectTransform scrollView, InputActions inputActions) { }

	protected virtual void OnUpdate() { }

	public void SetElements(SettingsElementView[] elementsView) { }

}

