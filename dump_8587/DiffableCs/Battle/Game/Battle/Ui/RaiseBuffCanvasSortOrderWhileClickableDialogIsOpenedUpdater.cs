namespace Game.Battle.Ui;

public class RaiseBuffCanvasSortOrderWhileClickableDialogIsOpenedUpdater : IUpdater
{
	private const int _decreaseSortingOrderOffset = 2; //Field offset: 0x0
	private readonly Canvas _canvas; //Field offset: 0x10
	private readonly ScreenOpenChecker _screenChecker; //Field offset: 0x18
	private readonly int _raisedSortingOrder; //Field offset: 0x20

	public RaiseBuffCanvasSortOrderWhileClickableDialogIsOpenedUpdater(Canvas canvas, GlobalModel globalModel, IRegisterDisposable disposable) { }

	[CompilerGenerated]
	private void <.ctor>b__4_0() { }

	private void SetRaised(bool isRaised) { }

	public override void Update() { }

}

