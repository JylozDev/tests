namespace Game.Global.PopupNotificationDialog;

public class IconNotificationModel
{
	private readonly Queue<LocalizedString> _notificationMessages; //Field offset: 0x10
	[CompilerGenerated]
	private int <Count>k__BackingField; //Field offset: 0x18

	public int Count
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool HasQueuedNotifications
	{
		 get { } //Length: 64
	}

	public IconNotificationModel() { }

	public void AddNotificationMessage(LocalizedString notificationString) { }

	[CompilerGenerated]
	public int get_Count() { }

	public bool get_HasQueuedNotifications() { }

	public LocalizedString GetNotificationMessage() { }

	[CompilerGenerated]
	public void set_Count(int value) { }

}

