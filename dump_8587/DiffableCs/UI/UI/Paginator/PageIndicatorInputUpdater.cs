namespace UI.Paginator;

public class PageIndicatorInputUpdater : IUpdater
{
	private readonly IPaginatorModel _model; //Field offset: 0x10
	private readonly PaginatorView _view; //Field offset: 0x18

	public PageIndicatorInputUpdater(IPaginatorModel model, PaginatorView view) { }

	public override void Update() { }

}

