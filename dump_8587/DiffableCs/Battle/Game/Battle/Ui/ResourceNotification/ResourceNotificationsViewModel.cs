namespace Game.Battle.Ui.ResourceNotification;

public class ResourceNotificationsViewModel
{
	public IDisposableContent<ResourceNotificationView> ViewToAdd; //Field offset: 0x10
	public readonly HashSet<IDisposableContent`1<ResourceNotificationView>> ViewsToRemove; //Field offset: 0x18
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"view", "timeToRemove"})]
	public readonly List<ValueTuple`2<IDisposableContent`1<ResourceNotificationView>, Int64>> ViewsToMove; //Field offset: 0x20

	public ResourceNotificationsViewModel() { }

}

