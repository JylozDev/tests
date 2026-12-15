namespace UI.Paginator;

public class PaginatorViewUpdater : IUpdater
{
	private readonly IPaginatorModel _model; //Field offset: 0x10
	private readonly PaginatorView _view; //Field offset: 0x18
	private int _totalPages; //Field offset: 0x20
	private int _currentPageIndex; //Field offset: 0x24

	public PaginatorViewUpdater(IPaginatorModel model, PaginatorView view) { }

	public override void Update() { }

}

