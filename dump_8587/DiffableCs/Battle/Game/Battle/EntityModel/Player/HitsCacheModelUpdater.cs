namespace Game.Battle.EntityModel.Player;

public class HitsCacheModelUpdater : IUpdater
{
	private readonly DisconnectInfoModel _disconnectInfoModel; //Field offset: 0x10
	private readonly TimeModel _time; //Field offset: 0x18
	private readonly HitsCacheModel _hitsCacheModel; //Field offset: 0x20
	private readonly HitsModel _hitsModel; //Field offset: 0x28
	private long _lastTs; //Field offset: 0x30

	public HitsCacheModelUpdater(DisconnectInfoModel disconnectInfoModel, TimeModel time, HitsCacheModel hitsCacheModel, HitsModel hitsModel) { }

	public override void Update() { }

}

