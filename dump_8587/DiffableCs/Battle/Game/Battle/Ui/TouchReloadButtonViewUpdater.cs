namespace Game.Battle.Ui;

public class TouchReloadButtonViewUpdater : IUpdater
{
	private readonly TouchReloadButtonView _touchReloadButtonView; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private bool _isReloading; //Field offset: 0x20

	public TouchReloadButtonViewUpdater(TouchReloadButtonView touchReloadButtonView, IBattleEntitiesModel battleEntitiesModel) { }

	public override void Update() { }

}

