namespace Models.Models.ProlongedInteraction;

public class ProlongedInteractionModel
{
	private readonly IPrimitiveData<Int32> _entityId; //Field offset: 0x10
	private readonly IPrimitiveData<Int64> _endTs; //Field offset: 0x18
	private readonly IPrimitiveData<MutuallyExclusiveProcessesDescription> _mutuallyExclusiveProcess; //Field offset: 0x20

	public long EndTs
	{
		 get { } //Length: 70
	}

	public int EntityId
	{
		 get { } //Length: 70
	}

	public bool IsInAnyProcess
	{
		 get { } //Length: 127
	}

	public MutuallyExclusiveProcessesDescription Process
	{
		 get { } //Length: 70
	}

	public ProlongedInteractionModel(IPrimitiveData<Int32> entityId, IPrimitiveData<Int64> endTs, IPrimitiveData<MutuallyExclusiveProcessesDescription> mutuallyExclusiveProcess) { }

	public long get_EndTs() { }

	public int get_EntityId() { }

	public bool get_IsInAnyProcess() { }

	public MutuallyExclusiveProcessesDescription get_Process() { }

	public bool IsInProcess(MutuallyExclusiveProcessesDescription process) { }

	private void Set(int entityId, long endTs, MutuallyExclusiveProcessesDescription description) { }

	public void Start(int entityId, long endTs, MutuallyExclusiveProcessesDescription process) { }

	public void Stop() { }

}

