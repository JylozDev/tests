namespace UI;

public class TouchPointerActionUpdater : IUpdater
{
	private readonly Action _clickAction; //Field offset: 0x10
	private readonly PointerButtonView _pointerButtonView; //Field offset: 0x18

	public TouchPointerActionUpdater(Action clickAction, PointerButtonView pointerButtonView) { }

	public override void Update() { }

}

