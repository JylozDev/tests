namespace Game.Global.Prison;

public class TermImprisonmentViewVisibilityUpdater : IUpdater
{
	private readonly TermImprisonmentView _view; //Field offset: 0x10
	private readonly ScreenOpenChecker _filter; //Field offset: 0x18
	private readonly bool _visibleWhenOpen; //Field offset: 0x20

	public TermImprisonmentViewVisibilityUpdater(TermImprisonmentView view, IScreenModel[] screens, bool visibleWhenOpen) { }

	public override void Update() { }

}

