namespace UI;

public class HoldButtonActionUpdater : IUpdater
{
	private readonly Action _holdAction; //Field offset: 0x10
	private readonly HoldPointerButtonView _holdPointerButton; //Field offset: 0x18

	public HoldButtonActionUpdater(Action holdAction, HoldPointerButtonView holdPointerButton) { }

	public override void Update() { }

}

