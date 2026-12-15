namespace Models.ClientNotification.ClientNotificationData;

public class NewRealmCreatedNotificationData : CompositeData, IPrimitiveData<NewRealmCreated>, IData
{
	private readonly RealmIdData _id; //Field offset: 0x20
	private readonly IPrimitiveData<RealmTypeDescription> _type; //Field offset: 0x28
	private readonly RealmNameData _name; //Field offset: 0x30
	private readonly TimestampData _startTs; //Field offset: 0x38
	private readonly RealmVersionData _version; //Field offset: 0x40

	public override NewRealmCreated Value
	{
		 get { } //Length: 511
		 set { } //Length: 238
	}

	public NewRealmCreatedNotificationData() { }

	public override NewRealmCreated get_Value() { }

	public override void set_Value(NewRealmCreated value) { }

}

