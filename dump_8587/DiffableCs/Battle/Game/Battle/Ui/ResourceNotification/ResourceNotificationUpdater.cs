namespace Game.Battle.Ui.ResourceNotification;

public class ResourceNotificationUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public ResourceNotificationsViewModel viewModel; //Field offset: 0x10

		public <>c__DisplayClass3_0() { }

		internal void <.ctor>b__0() { }

	}

	private readonly IUpdater _addUpdater; //Field offset: 0x10
	private readonly IUpdater _moveUpdater; //Field offset: 0x18
	private readonly IUpdater _removeUpdater; //Field offset: 0x20

	public ResourceNotificationUpdater(BattleModel battleModel, GlobalScreenContent globalScreenContent, IComponentInstantiateContent<ResourceNotificationView> viewContent, Transform container, ResourceNotificationViewDescription viewDescription, IRegisterDisposable registerDisposable, INow now) { }

	public override void Update() { }

}

