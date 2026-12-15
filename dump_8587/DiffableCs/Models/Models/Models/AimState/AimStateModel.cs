namespace Models.Models.AimState;

public class AimStateModel
{
	private readonly IPrimitiveData<Int64> _stateEndTs; //Field offset: 0x10
	private readonly IPrimitiveData<AimStateDescription> _state; //Field offset: 0x18
	private readonly IPrimitiveData<Int64> _cooldownEndTs; //Field offset: 0x20

	public long CooldownEndTs
	{
		 get { } //Length: 70
	}

	public long EndTs
	{
		 get { } //Length: 70
	}

	public bool IsCooldownActive
	{
		 get { } //Length: 143
	}

	public AimStateDescription State
	{
		 get { } //Length: 181
	}

	public AimStateModel(IPrimitiveData<Int64> stateEndTs, IPrimitiveData<AimStateDescription> state, IPrimitiveData<Int64> cooldownEndTs) { }

	public bool CheckStart(SprintModel sprint) { }

	public void Clear() { }

	public long get_CooldownEndTs() { }

	public long get_EndTs() { }

	public bool get_IsCooldownActive() { }

	public AimStateDescription get_State() { }

	public void Set(long endTs, AimStateDescription state) { }

	public void SetCooldown(long value) { }

	public void UnsetCooldown() { }

}

