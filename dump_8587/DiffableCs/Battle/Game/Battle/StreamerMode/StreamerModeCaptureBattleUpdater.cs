namespace Game.Battle.StreamerMode;

public class StreamerModeCaptureBattleUpdater : IUpdater
{
	private readonly Dictionary<IScreenModel, IChangeBufferValue`1<Boolean>> _unavailableDialogs; //Field offset: 0x10
	private readonly StreamerModeModel _streamerModeModel; //Field offset: 0x18

	public StreamerModeCaptureBattleUpdater(GlobalModel globalModel, BattleModel battleModel, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__2_0() { }

	private bool IsAnyUnavailableDialogVisible() { }

	public override void Update() { }

}

