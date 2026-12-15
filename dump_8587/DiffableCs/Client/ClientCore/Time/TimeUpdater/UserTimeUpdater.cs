namespace ClientCore.Time.TimeUpdater;

public class UserTimeUpdater : IUserTimeUpdater
{
	private readonly INow _now; //Field offset: 0x10
	private readonly UserTimeModel _time; //Field offset: 0x18
	private readonly ClientServerShiftModel _shiftModel; //Field offset: 0x20

	public UserTimeUpdater(INow now, UserTimeModel time) { }

	public override void Update() { }

}

