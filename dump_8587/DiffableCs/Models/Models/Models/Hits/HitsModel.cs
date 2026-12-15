namespace Models.Models.Hits;

public class HitsModel
{
	private readonly IPrimitiveData<Int64> _mask; //Field offset: 0x10
	private readonly IPrimitiveData<Int64> _ts; //Field offset: 0x18
	private long _tempMask; //Field offset: 0x20

	public long Mask
	{
		 get { } //Length: 70
	}

	public long Ts
	{
		 get { } //Length: 70
	}

	public HitsModel(IPrimitiveData<Int64> mask, IPrimitiveData<Int64> ts) { }

	public void ApplyData() { }

	public long get_Mask() { }

	public long get_Ts() { }

	public void SetHit(float x, float z, long ts) { }

}

