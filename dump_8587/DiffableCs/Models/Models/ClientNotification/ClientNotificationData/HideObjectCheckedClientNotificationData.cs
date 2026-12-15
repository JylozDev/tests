namespace Models.ClientNotification.ClientNotificationData;

public class HideObjectCheckedClientNotificationData : CompositeData, IPrimitiveData<HideObjectChecked>, IData
{
	private readonly IPrimitiveData<Boolean> _isEmpty; //Field offset: 0x20

	public override HideObjectChecked Value
	{
		 get { } //Length: 128
		 set { } //Length: 95
	}

	public HideObjectCheckedClientNotificationData() { }

	public override HideObjectChecked get_Value() { }

	public override void set_Value(HideObjectChecked value) { }

}

