namespace Models.ClientNotification.ClientNotificationData;

public class CriminalFledClientNotificationData : CompositeData, IPrimitiveData<CriminalFled>, IData
{
	private readonly IPrimitiveData<Int64> _publicId; //Field offset: 0x20
	private readonly IPrimitiveData<String> _name; //Field offset: 0x28
	private readonly IPrimitiveData<String> _clanTag; //Field offset: 0x30

	public override CriminalFled Value
	{
		 get { } //Length: 228
		 set { } //Length: 202
	}

	public CriminalFledClientNotificationData() { }

	public override CriminalFled get_Value() { }

	public override void set_Value(CriminalFled value) { }

}

