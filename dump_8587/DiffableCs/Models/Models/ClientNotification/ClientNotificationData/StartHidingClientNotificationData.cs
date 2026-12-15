namespace Models.ClientNotification.ClientNotificationData;

public class StartHidingClientNotificationData : CompositeData, IPrimitiveData<StartHiding>, IData
{
	private readonly IPrimitiveData<LocationHideObjectDescription> _hideObject; //Field offset: 0x20

	public override StartHiding Value
	{
		 get { } //Length: 128
		 set { } //Length: 94
	}

	public StartHidingClientNotificationData(ReadOnlyEnum<LocationHideObjectDescription> hideObjectDescriptions) { }

	public override StartHiding get_Value() { }

	public override void set_Value(StartHiding value) { }

}

