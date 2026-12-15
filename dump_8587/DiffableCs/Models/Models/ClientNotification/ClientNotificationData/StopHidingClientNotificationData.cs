namespace Models.ClientNotification.ClientNotificationData;

public class StopHidingClientNotificationData : CompositeData, IPrimitiveData<StopHiding>, IData
{
	private readonly IPrimitiveData<LocationHideObjectDescription> _hideObject; //Field offset: 0x20

	public override StopHiding Value
	{
		 get { } //Length: 128
		 set { } //Length: 94
	}

	public StopHidingClientNotificationData(ReadOnlyEnum<LocationHideObjectDescription> hideObjectDescriptions) { }

	public override StopHiding get_Value() { }

	public override void set_Value(StopHiding value) { }

}

