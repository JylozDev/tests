namespace Models.ClientNotification.ClientNotificationData;

public class GrandHeistClientNotificationData : CompositeData, IPrimitiveData<GrandHeist>, IData
{
	private readonly IPrimitiveData<GrandHeistDescription> _grandHeist; //Field offset: 0x20

	public override GrandHeist Value
	{
		 get { } //Length: 223
		 set { } //Length: 196
	}

	public GrandHeistClientNotificationData() { }

	public override GrandHeist get_Value() { }

	public override void set_Value(GrandHeist value) { }

}

