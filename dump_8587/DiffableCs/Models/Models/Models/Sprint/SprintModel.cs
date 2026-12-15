namespace Models.Models.Sprint;

public class SprintModel
{
	private readonly IPrimitiveData<Int64> _endTs; //Field offset: 0x10
	private readonly IPrimitiveModel<Boolean> _isActive; //Field offset: 0x18
	private readonly IPrimitiveData<Int64> _cooldownEndTs; //Field offset: 0x20
	private readonly long _transitionTime; //Field offset: 0x28
	private readonly long _cooldownTime; //Field offset: 0x30

	public long CooldownEndTs
	{
		 get { } //Length: 70
	}

	public bool IsActive
	{
		 get { } //Length: 70
	}

	public bool IsCooldown
	{
		 get { } //Length: 127
	}

	public bool IsInTransition
	{
		 get { } //Length: 127
	}

	public long TransitionEndTs
	{
		 get { } //Length: 70
	}

	public SprintModel(IPrimitiveData<Int64> endTs, IPrimitiveModel<Boolean> isActive, IPrimitiveData<Int64> cooldownEndTs, BattleCharacterConfig config) { }

	public long get_CooldownEndTs() { }

	public bool get_IsActive() { }

	public bool get_IsCooldown() { }

	public bool get_IsInTransition() { }

	public long get_TransitionEndTs() { }

	private void SetTransitionEndTs(long now) { }

	public void Start(long now) { }

	public void StartCooldown(long now) { }

	public void Stop() { }

	public void StopCooldown() { }

	public void StopTransition() { }

}

