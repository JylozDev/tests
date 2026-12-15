namespace Game.Battle.HitBoxes;

public class PlayerSkeletonUpdater : IUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly ContentCacheModel _contentCache; //Field offset: 0x18
	private readonly TimeModel _time; //Field offset: 0x20
	private readonly BattleModeDescription _battleMode; //Field offset: 0x28

	public PlayerSkeletonUpdater(IBattleEntitiesModel battleEntitiesModel, ContentCacheModel contentCache, TimeModel time, BattleModeDescription battleMode) { }

	public override void Update() { }

}

