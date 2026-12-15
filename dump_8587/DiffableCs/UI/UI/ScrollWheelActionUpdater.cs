namespace UI;

public class ScrollWheelActionUpdater : IUpdater
{
	private readonly Action<Int32> _scrollAction; //Field offset: 0x10
	private readonly ScrollWheelView _scrollWheelView; //Field offset: 0x18

	public ScrollWheelActionUpdater(Action<Int32> scrollAction, ScrollWheelView scrollWheelView) { }

	public override void Update() { }

}

