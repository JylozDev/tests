namespace ClientCore.Time;

public class UserTimeModel
{
	private const float _valueInTimeChangeSpeed = 0,5; //Field offset: 0x0
	[CompilerGenerated]
	private readonly ISetNow <ServerNow>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly ClientServerShiftModel <ShiftModel>k__BackingField; //Field offset: 0x18

	public ISetNow ServerNow
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ClientServerShiftModel ShiftModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public UserTimeModel(INow now) { }

	[CompilerGenerated]
	public ISetNow get_ServerNow() { }

	[CompilerGenerated]
	public ClientServerShiftModel get_ShiftModel() { }

}

