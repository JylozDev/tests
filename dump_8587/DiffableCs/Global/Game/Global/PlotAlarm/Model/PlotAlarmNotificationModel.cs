namespace Game.Global.PlotAlarm.Model;

public class PlotAlarmNotificationModel
{
	private const long _showingDelay = 1000; //Field offset: 0x0
	private readonly Dictionary<Int64, PlotAlarmNotification> _notificationsQueue; //Field offset: 0x10

	public PlotAlarmNotificationModel() { }

	public bool TryDequeue(long now, out PlotAlarmNotification notification) { }

	public void TryEnqueue(PlotAlarmNotification notification) { }

	public bool TryPeek(long now, out PlotAlarmNotification notification) { }

}

