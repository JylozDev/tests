namespace Game.Battle.Ui.ResourceNotification;

public class ResourceNotificationsRemoveUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public IDisposableContent<ResourceNotificationView> view; //Field offset: 0x10

		public <>c__DisplayClass4_0() { }

		internal bool <Update>b__0(ValueTuple<IDisposableContent`1<ResourceNotificationView>, Int64> v) { }

	}

	private readonly ResourceNotificationsViewModel _viewsModel; //Field offset: 0x10
	private readonly INow _now; //Field offset: 0x18
	public readonly List<IDisposableContent`1<ResourceNotificationView>> _viewsToRemove; //Field offset: 0x20

	public ResourceNotificationsRemoveUpdater(ResourceNotificationsViewModel viewsModel, INow now) { }

	public override void Update() { }

}

