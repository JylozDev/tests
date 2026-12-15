namespace Game.Global.SettingsDialog.Updaters;

public abstract class ButtonStepperSettingUpdater : UpdaterPoolItem, IUpdater
{
	private readonly EqualityComparer<T> _comparer; //Field offset: 0x0
	private StepperView _stepperView; //Field offset: 0x0
	private IChangeBufferValue<T> _setting; //Field offset: 0x0
	private T[] _values; //Field offset: 0x0
	private int _amount; //Field offset: 0x0
	private Func<Int32, String> _getString; //Field offset: 0x0
	private bool _inverse; //Field offset: 0x0
	private int _currentIndex; //Field offset: 0x0

	protected ButtonStepperSettingUpdater`1() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	private int GetIndexByTemporaryValue(T value) { }

	protected void Init(StepperView stepperView, IChangeBufferValue<T> setting, T[] values, Func<Int32, String> getString, bool inverse = false) { }

	private void Initialize() { }

	protected virtual void OnUpdate() { }

}

