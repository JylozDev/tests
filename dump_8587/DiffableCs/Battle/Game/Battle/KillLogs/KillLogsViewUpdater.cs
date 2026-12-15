namespace Game.Battle.KillLogs;

public class KillLogsViewUpdater : IUpdater
{
	private readonly BattleModel _battleModel; //Field offset: 0x10
	private readonly KillLogsView _killLogsView; //Field offset: 0x18
	private readonly PooledLoadedComponentContent<KillLogLineView> _killLogContent; //Field offset: 0x20
	private readonly HashSet<IDisposableContent`1<KillLogLineView>> _activeContent; //Field offset: 0x28
	private readonly HashSet<IDisposableContent`1<KillLogLineView>> _contentToRemove; //Field offset: 0x30
	private float _currentDelay; //Field offset: 0x38

	public KillLogsViewUpdater(GlobalModel globalModel, BattleModel battleModel, BattleScreenContent battleScreenContent, KillLogsView uiViewKillLogsView, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__6_0() { }

	private void CreateLog(KillLog killLog) { }

	private void RemoveLog(IDisposableContent<KillLogLineView> logContent) { }

	private void RemoveLogs() { }

	public override void Update() { }

	private void UpdateLogs() { }

}

