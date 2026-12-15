namespace Models.ClientNotification.ClientNotificationData;

public class CriminalNeutralizeRewardClientNotificationData : CompositeData, IPrimitiveData<CriminalNeutralizeReward>, IData
{
	private readonly IPrimitiveData<Int64> _publicId; //Field offset: 0x20
	private readonly IPrimitiveData<String> _name; //Field offset: 0x28
	private readonly IPrimitiveData<String> _clanTag; //Field offset: 0x30

	public override CriminalNeutralizeReward Value
	{
		 get { } //Length: 228
		 set { } //Length: 202
	}

	public CriminalNeutralizeRewardClientNotificationData() { }

	public override CriminalNeutralizeReward get_Value() { }

	public override void set_Value(CriminalNeutralizeReward value) { }

}

