namespace Game.Battle.Entities.WindowBlinds;

public class WindowBlindsEntityViewUpdater : IUpdater
{
	private readonly IUpdater _updater; //Field offset: 0x10

	public WindowBlindsEntityViewUpdater(WindowBlindsEntityModel windowBlindsEntityModel, WindowBlindsView view, bool shouldSetupTargetActions, GlobalModel globalModel, BattleModel battleModel, BattleScreenContent content, IRegisterDisposable registerDisposable, ITargetSubsystem targetSubsystem) { }

	public override void Update() { }

}

