namespace Models.Models.SecurityAlarmLocationQueueModel;

public class SecurityAlarmQueueLocationModel
{
	private readonly long _alarmDuration; //Field offset: 0x10
	private readonly LocationSecurityAlarmsModel _locationSecurityAlarmsModel; //Field offset: 0x18
	private readonly ILinkedQueue<SecurityAlarmModel> _queue; //Field offset: 0x20

	public SecurityAlarmQueueLocationModel(long alarmDuration, LocationSecurityAlarmsModel locationSecurityAlarmsModel) { }

	public SecurityAlarmModel ClosestEnd() { }

	public bool IsEmpty() { }

	public void ResetAlarm(SecurityAlarmModel model) { }

	private void SetEndTs(long endTs, SecurityAlarmModel model) { }

	public void StartAlarm(SecurityAlarmModel model, long now) { }

}

