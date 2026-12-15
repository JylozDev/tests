namespace UI;

public class ClickableListInputUpdater : IUpdater
{
	private readonly ClickableListModel _model; //Field offset: 0x10
	private readonly Action _onClickAction; //Field offset: 0x18

	public ClickableListInputUpdater(ClickableListModel model, Action onClickAction) { }

	public override void Update() { }

}

