namespace Game.Battle.Entities.SafeDoor.ClosePanel;

public class SafeClosePanelUpdater : IStoppedUpdater
{
	private readonly IStoppedUpdater _updater; //Field offset: 0x10

	public SafeClosePanelUpdater(GlobalModel globalModel, BattleModel battleModel, SafeDoorModel safeDoorModel, SafeClosePanelModel safeClosePanelModel, ITargetSubsystem targetSubsystem, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, LocationScreenViewModel locationScreenViewModel, IRegisterDisposable registerDisposable) { }

	public override void Stop() { }

	public override void Update() { }

}

