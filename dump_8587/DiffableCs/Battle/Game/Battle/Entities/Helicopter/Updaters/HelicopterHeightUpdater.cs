namespace Game.Battle.Entities.Helicopter.Updaters;

public class HelicopterHeightUpdater : IUpdater
{
	private readonly HelicopterHeightView _helicopterHeightView; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private float _heightProgress; //Field offset: 0x20

	public HelicopterHeightUpdater(IBattleEntitiesModel battleEntitiesModel, HelicopterHeightView helicopterHeightView) { }

	private float GetHeightProgress(HelicopterModel helicopter) { }

	public override void Update() { }

}

