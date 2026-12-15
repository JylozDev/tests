namespace Game.Battle.Target;

public class MultiActionInputUpdater : IUpdater
{
	private readonly InputModel _inputModel; //Field offset: 0x10
	private readonly PointerButtonView _button; //Field offset: 0x18
	private readonly TargetModel _targetModel; //Field offset: 0x20
	private readonly int _pointerButtonViewIndex; //Field offset: 0x28
	private readonly PointerTriggerMode _triggerMode; //Field offset: 0x2C
	private bool _isTriggered; //Field offset: 0x30

	public MultiActionInputUpdater(InputModel inputModel, PointerButtonView button, TargetModel targetModel, int pointerButtonViewIndex, PointerTriggerMode triggerMode = 1) { }

	private bool ConsumeClicked() { }

	public override void Update() { }

}

