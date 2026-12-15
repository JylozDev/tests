namespace Game.Battle.Inputs;

public class MultiButtonTouchInputUpdater : IUpdater
{
	private readonly InputModel _inputModel; //Field offset: 0x10
	private readonly PointerTriggerMode _triggerMode; //Field offset: 0x18
	private readonly PointerButtonView[] _buttonViews; //Field offset: 0x20

	public MultiButtonTouchInputUpdater(InputModel inputModel, PointerTriggerMode triggerMode, PointerButtonView[] buttonViews) { }

	private bool ConsumeClicked(PointerButtonView button) { }

	private bool IsAnyButtonTriggered() { }

	private bool IsTriggered(PointerButtonView button) { }

	public override void Update() { }

}

