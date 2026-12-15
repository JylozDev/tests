namespace Game.Battle.Unlock;

public class InterruptOnReconnectDialogUpdater : IUpdater
{
	private readonly BattleInputModel _battleInputModel; //Field offset: 0x10
	private readonly IScreenModel[] _screensModel; //Field offset: 0x18
	private readonly IScreenModel _reconnectScreenModel; //Field offset: 0x20
	private readonly ProlongedActionProcessModel _prolongedActionProcessModel; //Field offset: 0x28

	public InterruptOnReconnectDialogUpdater(IScreenModel reconnectScreenModel, BattleInputModel battleInputModel, ProlongedActionProcessModel prolongedActionProcessModel) { }

	public override void Update() { }

}

