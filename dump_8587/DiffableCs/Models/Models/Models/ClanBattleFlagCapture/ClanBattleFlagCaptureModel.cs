namespace Models.Models.ClanBattleFlagCapture;

public class ClanBattleFlagCaptureModel
{
	private readonly IPrimitiveData<Int32> _progress; //Field offset: 0x10
	private readonly IPrimitiveData<Boolean> _isPause; //Field offset: 0x18

	public bool IsFinished
	{
		 get { } //Length: 141
	}

	public bool IsPaused
	{
		 get { } //Length: 70
		 set { } //Length: 73
	}

	public int Progress
	{
		 get { } //Length: 70
		 set { } //Length: 71
	}

	public ClanBattleFlagCaptureModel(IPrimitiveData<Int32> progress, IPrimitiveData<Boolean> isPause) { }

	public bool get_IsFinished() { }

	public bool get_IsPaused() { }

	public int get_Progress() { }

	public void set_IsPaused(bool value) { }

	public void set_Progress(int value) { }

}

