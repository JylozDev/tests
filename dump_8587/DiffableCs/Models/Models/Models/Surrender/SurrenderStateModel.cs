namespace Models.Models.Surrender;

public class SurrenderStateModel
{
	private readonly IPrimitiveData<Int64> _ts; //Field offset: 0x10

	public bool IsActive
	{
		 get { } //Length: 127
	}

	public long Ts
	{
		 get { } //Length: 70
	}

	public SurrenderStateModel(IPrimitiveData<Int64> ts) { }

	public void Clear() { }

	public bool get_IsActive() { }

	public long get_Ts() { }

	public SurrenderState GetState(long now) { }

	public void Start(long now) { }

	public void Stop(long now) { }

}

