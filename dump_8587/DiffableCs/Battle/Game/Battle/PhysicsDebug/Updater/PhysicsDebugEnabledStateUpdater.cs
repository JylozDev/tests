namespace Game.Battle.PhysicsDebug.Updater;

public class PhysicsDebugEnabledStateUpdater : IUpdater
{
	private readonly PhysicsDebugModel _model; //Field offset: 0x10
	private readonly PhysicsDebugView _view; //Field offset: 0x18
	private readonly IIncomingPhysicsDebugDataModel _incomingPhysicsDebugDataModel; //Field offset: 0x20
	private readonly TimeModel _time; //Field offset: 0x28
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x30
	private readonly IPhysicsDebugModel _physicsDebugModel; //Field offset: 0x38

	public PhysicsDebugEnabledStateUpdater(PhysicsDebugModel model, PhysicsDebugView view, IIncomingPhysicsDebugDataModel incomingPhysicsDebugDataModel, TimeModel time, IBattleEntitiesModel battleEntitiesModel, IPhysicsDebugModel physicsDebugModel) { }

	private void RemoveOlderRecordsFromTimeline(long tickIndex, List<PhysicsDebugTickData> timeline) { }

	public override void Update() { }

	private void UpdateClientTimeline(long oldestTickIndexFromServerTimeline) { }

	private void UpdateServerTimeline() { }

	private void UpdateViewTimeline(long oldestTickIndexFromServerTimeline) { }

}

