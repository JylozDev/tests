namespace Models.Models.SurrenderCommand;

public class SurrenderCommandModel
{
	private readonly IPrimitiveData<Int64> _ts; //Field offset: 0x10

	public long Ts
	{
		 get { } //Length: 70
	}

	public SurrenderCommandModel(IPrimitiveData<Int64> ts) { }

	public long get_Ts() { }

	public bool IsCooldownActive(long now) { }

	public bool IsScreamActive(long now) { }

	public void Set(long now) { }

}

