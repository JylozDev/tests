namespace Game.Battle.EntityModel.AccessEntity;

public class AccessEntityViewUpdater : IStoppedUpdater
{
	private readonly IStoppedUpdater _animationUpdater; //Field offset: 0x10
	private readonly AccessEntityProgressMarkerUpdater _progressMarkerUpdater; //Field offset: 0x18
	private readonly AccessEntityNotificationUpdater _notificationUpdater; //Field offset: 0x20
	private readonly AccessEntityTargetHintUpdater _targetHintUpdater; //Field offset: 0x28

	public AccessEntityViewUpdater(AccessEntityModel accessEntityModel, LocationBuildingDescription building, BattleModel battleModel, LocationScreenViewModel locationScreenViewModel, ITargetSubsystem targetSubsystem, BattleScreenContent battleScreenContent, GlobalScreenContent globalScreenContent, GlobalModel globalModel, INow now, IRegisterDisposable registerDisposable) { }

	public override void Stop() { }

	public override void Update() { }

}

