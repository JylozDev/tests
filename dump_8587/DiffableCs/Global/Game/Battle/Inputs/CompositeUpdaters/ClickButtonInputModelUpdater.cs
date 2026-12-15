namespace Game.Battle.Inputs.CompositeUpdaters;

public class ClickButtonInputModelUpdater : IUpdater
{
	private readonly InputModel _inputModel; //Field offset: 0x10
	private readonly ClickButtonView _view; //Field offset: 0x18

	public ClickButtonInputModelUpdater(InputModel inputModel, ClickButtonView view) { }

	public override void Update() { }

}

