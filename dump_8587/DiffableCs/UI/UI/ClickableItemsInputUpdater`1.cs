namespace UI;

public class ClickableItemsInputUpdater : IUpdater
{
	private readonly ClickableItemsModel<T> _model; //Field offset: 0x0
	private readonly Action<T> _onClickAction; //Field offset: 0x0

	public ClickableItemsInputUpdater`1(ClickableItemsModel<T> model, Action<T> onClickAction) { }

	public override void Update() { }

}

