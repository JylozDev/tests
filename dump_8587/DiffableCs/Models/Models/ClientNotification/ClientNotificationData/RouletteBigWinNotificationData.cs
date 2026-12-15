namespace Models.ClientNotification.ClientNotificationData;

public class RouletteBigWinNotificationData : CompositeData, IPrimitiveData<RouletteBigWin>, IData
{
	private readonly IPrimitiveData<Int64> _publicId; //Field offset: 0x20
	private readonly IPrimitiveData<String> _name; //Field offset: 0x28
	private readonly IPrimitiveData<String> _clanTag; //Field offset: 0x30
	private readonly IPrimitiveData<Int32> _amount; //Field offset: 0x38

	public override RouletteBigWin Value
	{
		 get { } //Length: 283
		 set { } //Length: 265
	}

	public RouletteBigWinNotificationData() { }

	public override RouletteBigWin get_Value() { }

	public override void set_Value(RouletteBigWin value) { }

}

