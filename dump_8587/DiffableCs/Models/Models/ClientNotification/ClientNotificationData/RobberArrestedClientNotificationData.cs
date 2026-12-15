namespace Models.ClientNotification.ClientNotificationData;

public class RobberArrestedClientNotificationData : CompositeData, IPrimitiveData<RobberArrested>, IData
{
	private readonly IPrimitiveData<Int64> _publicId; //Field offset: 0x20
	private readonly IPrimitiveData<String> _name; //Field offset: 0x28
	private readonly IPrimitiveData<String> _clanTag; //Field offset: 0x30
	private readonly IPrimitiveData<Boolean> _isWanted; //Field offset: 0x38

	public override RobberArrested Value
	{
		 get { } //Length: 284
		 set { } //Length: 267
	}

	public RobberArrestedClientNotificationData() { }

	public override RobberArrested get_Value() { }

	public override void set_Value(RobberArrested value) { }

}

