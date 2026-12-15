namespace Game.Global.SettingsDialog;

public class InputActionBinder
{
	private readonly InputsEnabledModel _inputsEnabledModel; //Field offset: 0x10
	private RebindingOperation _rebindingOperation; //Field offset: 0x18
	private Action<Boolean> _onCompleteRebindingAction; //Field offset: 0x20
	private bool _isRebinding; //Field offset: 0x28
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"action", "bindingIndex", "cancelControl", "onCompleteRebindingAction", "hasMouseScroll"})]
	private ValueTuple<InputAction, Int32, InputControl, Action`1<Boolean>, Boolean> _inputParameters; //Field offset: 0x30

	public InputActionBinder(InputsEnabledModel inputsEnabledModel) { }

	public void CancelRebinding() { }

	public void ExcludeLMB() { }

	public void ForceStopRebinding() { }

	public void IncludeLMB() { }

	private void RebindComplete(RebindingOperation operation) { }

	public void StartRebinding(InputAction action, int bindingIndex, InputControl cancelControl, Action<Boolean> onCompleteRebindingAction, bool hasMouseScroll, bool excludeLMB) { }

}

