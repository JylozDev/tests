namespace Models.Models.BecomeRobber;

public class BecomeRobberModel
{
	private readonly IPrimitiveData<Int64> _ts; //Field offset: 0x10
	private readonly IPrimitiveData<MutuallyExclusiveProcessesDescription> _mutuallyExclusiveProcess; //Field offset: 0x18
	private readonly MutuallyExclusiveProcessesDescription _process; //Field offset: 0x20

	public long EndTs
	{
		 get { } //Length: 70
	}

	public bool IsActive
	{
		 get { } //Length: 301
	}

	public BecomeRobberModel(IPrimitiveData<Int64> ts, IPrimitiveData<MutuallyExclusiveProcessesDescription> mutuallyExclusiveProcess) { }

	public long get_EndTs() { }

	public bool get_IsActive() { }

	public void Start(long now) { }

	public void Stop() { }

}

