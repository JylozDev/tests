namespace Models.Models.QuickSlotSelectProgress;

public class QuickSlotSelectProgressModel
{
	private readonly IPrimitiveData<Int64> _ts; //Field offset: 0x10

	public long EndTs
	{
		 get { } //Length: 70
		 set { } //Length: 88
	}

	public bool IsInProcess
	{
		 get { } //Length: 127
	}

	public QuickSlotSelectProgressModel(IPrimitiveData<Int64> ts) { }

	public long get_EndTs() { }

	public bool get_IsInProcess() { }

	public void set_EndTs(long value) { }

}

