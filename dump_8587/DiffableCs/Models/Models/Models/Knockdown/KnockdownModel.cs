namespace Models.Models.Knockdown;

public class KnockdownModel
{
	private readonly IPrimitiveData<Int64> _endTs; //Field offset: 0x10
	private readonly IPrimitiveData<Boolean> _isKnockedForward; //Field offset: 0x18

	public long EndTs
	{
		 get { } //Length: 70
	}

	public long EnterStateEndTs
	{
		 get { } //Length: 156
	}

	public long IdleStateEndTs
	{
		 get { } //Length: 143
	}

	public bool IsActive
	{
		 get { } //Length: 143
	}

	public bool IsKnockedForward
	{
		 get { } //Length: 70
	}

	public long StartTs
	{
		 get { } //Length: 143
	}

	public KnockdownModel(IPrimitiveData<Int64> endTs, IPrimitiveData<Boolean> isKnockedForward) { }

	public long get_EndTs() { }

	public long get_EnterStateEndTs() { }

	public long get_IdleStateEndTs() { }

	public bool get_IsActive() { }

	public bool get_IsKnockedForward() { }

	public long get_StartTs() { }

	public bool IsEnterState(long now) { }

	public bool IsIdleState(long now) { }

	public bool IsLeaveState(long now) { }

	public void Start(long now, bool isKnockedForward) { }

	public void Stop() { }

}

