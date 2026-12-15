namespace Models.ClientNotification.ClientNotificationData;

public class CriminalNeutralizedClientNotificationData : CompositeData, IPrimitiveData<CriminalNeutralized>, IData
{
	private readonly IPrimitiveData<Int64> _publicId; //Field offset: 0x20
	private readonly IPrimitiveData<String> _name; //Field offset: 0x28
	private readonly IPrimitiveData<String> _clanTag; //Field offset: 0x30

	public override CriminalNeutralized Value
	{
		 get { } //Length: 228
		 set { } //Length: 202
	}

	public CriminalNeutralizedClientNotificationData() { }

	public override CriminalNeutralized get_Value() { }

	public override void set_Value(CriminalNeutralized value) { }

}

