namespace Models.Models.BuildingResetTime;

public class BuildingResetTimeModel
{
	private readonly IPrimitiveData<Int64> _ts; //Field offset: 0x10
	private readonly IPrimitiveData<Int32> _resetEmptyAttempts; //Field offset: 0x18
	private readonly long _time; //Field offset: 0x20

	public bool IsMaxResetEmptyAttempts
	{
		 get { } //Length: 141
	}

	public bool IsStarted
	{
		 get { } //Length: 127
	}

	public long Ts
	{
		 get { } //Length: 70
	}

	public BuildingResetTimeModel(IPrimitiveData<Int64> ts, IPrimitiveData<Int32> resetEmptyAttempts, long time) { }

	public bool get_IsMaxResetEmptyAttempts() { }

	public bool get_IsStarted() { }

	public long get_Ts() { }

	public void Prolong() { }

	public void Start(long now) { }

	public void Stop() { }

}

