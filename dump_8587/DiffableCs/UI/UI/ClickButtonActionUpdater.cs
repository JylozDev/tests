namespace UI;

public class ClickButtonActionUpdater : IUpdater
{
	private readonly Action _clickAction; //Field offset: 0x10
	private readonly ClickButtonView _clickButtonView; //Field offset: 0x18

	public ClickButtonActionUpdater(Action clickAction, ClickButtonView clickButtonView) { }

	public ClickButtonActionUpdater(Action clickAction, CompositeButtonView compositeButtonView) { }

	public override void Update() { }

}

