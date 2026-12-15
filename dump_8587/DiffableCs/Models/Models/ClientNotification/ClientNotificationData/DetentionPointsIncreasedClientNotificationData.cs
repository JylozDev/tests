namespace Models.ClientNotification.ClientNotificationData;

public class DetentionPointsIncreasedClientNotificationData : CompositeData, IPrimitiveData<DetentionPointsIncreased>, IData
{
	private readonly IPrimitiveData<DetentionPointsActionTypeDescription> _actionType; //Field offset: 0x20

	public override DetentionPointsIncreased Value
	{
		 get { } //Length: 223
		 set { } //Length: 196
	}

	public DetentionPointsIncreasedClientNotificationData() { }

	public override DetentionPointsIncreased get_Value() { }

	public override void set_Value(DetentionPointsIncreased value) { }

}

