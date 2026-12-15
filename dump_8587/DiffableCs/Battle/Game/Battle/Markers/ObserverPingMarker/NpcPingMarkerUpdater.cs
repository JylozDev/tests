namespace Game.Battle.Markers.ObserverPingMarker;

public class NpcPingMarkerUpdater : IStoppedUpdater
{
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x10
	private readonly PingMarkerCollidersModel _pingMarkerCollidersModel; //Field offset: 0x18
	private readonly ITargetObject _targetObject; //Field offset: 0x20
	private PingMarkTypeDescription _result; //Field offset: 0x28

	public NpcPingMarkerUpdater(IBattleEntitiesModel battleEntitiesModel, PingMarkerCollidersModel pingMarkerCollidersModel, ITargetObject targetObject, IRegisterDisposable registerDisposable) { }

	public override void Stop() { }

	public override void Update() { }

}

