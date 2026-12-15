namespace Game.Battle.CopSalary;

public class CopSalaryDialogUpdater : UpdaterPoolItem, IUpdater
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Boolean> <>9__2_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <Init>b__2_0() { }

	}

	private readonly List<IUpdater> _updaters; //Field offset: 0x20
	private IDisposable _copSalaryDisposableContent; //Field offset: 0x28

	public CopSalaryDialogUpdater() { }

	private override void Core.Updater.IUpdater.Update() { }

	protected virtual void Dispose() { }

	public CopSalaryDialogUpdater Init(CopSalary currentInventoryModel, InputActions inputActions, GlobalModel globalModel, GlobalScreenContent globalScreenContent, BattleScreenContent battleScreenContent, UpdaterPool updaterPool, Transform canvasParent, BattleModel battleModel, BattleActions actions, PersonalNotificationModel notificationModel, PlayerEntityModel player, Camera uiCamera, IRegisterDisposable registerDisposable) { }

	protected virtual void OnUpdate() { }

}

