namespace Models.ClientNotification.ClientNotificationData;

public class LocationPlotAlarmNotificationData : CompositeData, IPrimitiveData<LocationPlotAlarm>, IData
{
	private readonly IPrimitiveData<Int64> _ownerPublicId; //Field offset: 0x20
	private readonly IPrimitiveData<String> _ownerName; //Field offset: 0x28

	public override LocationPlotAlarm Value
	{
		 get { } //Length: 179
		 set { } //Length: 162
	}

	public LocationPlotAlarmNotificationData() { }

	public override LocationPlotAlarm get_Value() { }

	public override void set_Value(LocationPlotAlarm value) { }

}

