namespace Models.Models.VehicleLeave;

public class VehicleLeaveModel
{
	private readonly IPrimitiveData<Int64> _endTs; //Field offset: 0x10

	public long EndTs
	{
		 get { } //Length: 70
	}

	public bool IsActive
	{
		 get { } //Length: 143
	}

	public VehicleLeaveModel(IPrimitiveData<Int64> endTs) { }

	public long get_EndTs() { }

	public bool get_IsActive() { }

	public void Start(long now) { }

	public void Stop() { }

}

