namespace Models.Models.ReadyCheck;

public class BattleReadyCheckModel
{
	private readonly IPrimitiveData<Int64> _endTs; //Field offset: 0x10
	private readonly IPrimitiveData<Int32> _entityId; //Field offset: 0x18
	private readonly long _duration; //Field offset: 0x20

	public long EndTs
	{
		 get { } //Length: 70
	}

	public bool IsActive
	{
		 get { } //Length: 127
	}

	public BattleReadyCheckModel(IPrimitiveData<Int64> endTs, IPrimitiveData<Int32> entityId, long duration) { }

	public long get_EndTs() { }

	public bool get_IsActive() { }

	private void Set(long ts, int entityId) { }

	public void Start(long now, int entityId = -1) { }

	public void Stop() { }

}

