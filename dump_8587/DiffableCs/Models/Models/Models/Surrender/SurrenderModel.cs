namespace Models.Models.Surrender;

public class SurrenderModel
{
	private readonly SurrenderStateModel _surrenderStateModel; //Field offset: 0x10
	private readonly IPrimitiveData<Int64> _cooldownTs; //Field offset: 0x18

	public long CooldownTs
	{
		 get { } //Length: 70
	}

	public bool IsActive
	{
		 get { } //Length: 29
	}

	public long Ts
	{
		 get { } //Length: 76
	}

	public SurrenderModel(SurrenderStateModel surrenderStateModel, IPrimitiveData<Int64> cooldownTs) { }

	public void Clear() { }

	public long get_CooldownTs() { }

	public bool get_IsActive() { }

	public long get_Ts() { }

	public SurrenderState GetState(long now) { }

	public bool IsOnCooldown(long now) { }

	public void Start(long now) { }

	public void Stop(long now) { }

}

