namespace Game.Battle.Inputs;

public class ShotInputUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly IStoppedUpdater[] _updaters; //Field offset: 0x18
	private bool _isStopped; //Field offset: 0x20

	public ShotInputUpdater(BattleModel battleModel) { }

	public override void Update() { }

}

