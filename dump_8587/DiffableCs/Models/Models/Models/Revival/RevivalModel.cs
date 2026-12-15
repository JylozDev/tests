namespace Models.Models.Revival;

public class RevivalModel
{
	private readonly Dictionary<Int32, Int64> _revivalEndTsByReviveInitiator; //Field offset: 0x10
	private readonly ILinkedQueue<Int32> _reviveInitiators; //Field offset: 0x18
	private readonly IPrimitiveData<Int64> _reviveEndTs; //Field offset: 0x20

	public bool IsActive
	{
		 get { } //Length: 127
	}

	public long ReviveEndTs
	{
		 get { } //Length: 70
	}

	public RevivalModel(IPrimitiveData<Int64> reviveEndTs) { }

	public void Finish(int reviveInitiator) { }

	public bool get_IsActive() { }

	public long get_ReviveEndTs() { }

	public void Interrupt(int reviveInitiator) { }

	public void Start(int reviveInitiator, long endTs) { }

}

