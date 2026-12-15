namespace Game.Global.PopupNotificationDialog;

public class PopupNotificationsModel
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<PopupNotification, PopupNotification, PopupNotification> <>9__1_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal PopupNotification <TryGetFirstNotification>b__1_0(PopupNotification current, PopupNotification item) { }

	}

	private readonly List<PopupNotification> _notifications; //Field offset: 0x10

	public PopupNotificationsModel() { }

	public void AddNotification(PopupNotification model) { }

	public void RemoveNotification(PopupNotification model) { }

	public bool TryGetFirstNotification(out PopupNotification model) { }

}

