namespace Game.Battle.Ui;

public class CarSirenViewUpdater : IUpdater
{
	private readonly ISirenView _carSirenButtonView; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18

	public CarSirenViewUpdater(ISirenView carSirenButtonView, IBattleEntitiesModel battleEntitiesModel) { }

	public override void Update() { }

}

