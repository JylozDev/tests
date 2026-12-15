namespace Models.ClientNotification.ClientNotificationData;

public class TakeConquestItemsCashRewardClientNotificationData : CompositeData, IPrimitiveData<TakeConquestItemsCashReward>, IData
{
	private readonly IPrimitiveData<String> _clanName; //Field offset: 0x20

	public override TakeConquestItemsCashReward Value
	{
		 get { } //Length: 128
		 set { } //Length: 94
	}

	public TakeConquestItemsCashRewardClientNotificationData() { }

	public override TakeConquestItemsCashReward get_Value() { }

	public override void set_Value(TakeConquestItemsCashReward value) { }

}

