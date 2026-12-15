namespace Game.Global.ModalDialog;

public class SliderInputFieldUpdater : UpdaterPoolItem, IUpdater
{
	private SliderInputFieldModel _fieldModel; //Field offset: 0x20
	private SliderInputFieldView _fieldView; //Field offset: 0x28
	private int _previousValue; //Field offset: 0x30

	public SliderInputFieldUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public SliderInputFieldUpdater Init(SliderInputFieldModel fieldModel, SliderInputFieldView fieldView) { }

	protected virtual void OnUpdate() { }

	private void ParseInputFieldValue() { }

	private void SetValue(int value) { }

	private void SetValueClampMinMax(int value) { }

}

