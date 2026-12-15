namespace Game.Battle;

public class DelayedInputActionModel
{
	private readonly InputModel _inputModel; //Field offset: 0x10
	private float _startTs; //Field offset: 0x18
	private Action _action; //Field offset: 0x20
	private float _endTs; //Field offset: 0x28

	public DelayedInputActionModel(InputModel inputModel) { }

	public void Clear() { }

	public void Delay(Action action, float delay) { }

	public bool TryGetProgress(out float progress) { }

	public bool TryInvokeAction() { }

}

