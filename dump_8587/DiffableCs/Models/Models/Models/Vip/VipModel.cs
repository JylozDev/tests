namespace Models.Models.Vip;

public class VipModel
{
	private readonly IPrimitiveData<Int64> _endTs; //Field offset: 0x10

	public long EndTs
	{
		 get { } //Length: 70
	}

	public VipModel(IPrimitiveData<Int64> endTs) { }

	public void Activate(long endTs) { }

	public void Deactivate() { }

	public long get_EndTs() { }

	public bool IsActive(long now) { }

}

