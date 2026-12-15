namespace Models.Models.LocationSecurityAlarms;

public class LocationSecurityAlarmsModel
{
	private readonly LocationSecurityAlarmsData _data; //Field offset: 0x10

	public LocationSecurityAlarmsModel(LocationSecurityAlarmsData data) { }

	public long GetEndTs(LocationSecurityAlarmDescription description) { }

	public void SetEndTs(LocationSecurityAlarmDescription description, long ts) { }

}

