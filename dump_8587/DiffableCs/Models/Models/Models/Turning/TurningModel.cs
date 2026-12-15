namespace Models.Models.Turning;

public class TurningModel
{
	private readonly IPrimitiveData<Int64> _turningStartTs; //Field offset: 0x10
	private readonly IPrimitiveData<Boolean> _turningToLeftSide; //Field offset: 0x18
	private readonly IPrimitiveData<Single> _turningOriginYaw; //Field offset: 0x20

	public bool InProcessState
	{
		 get { } //Length: 143
	}

	public bool IsLeftSide
	{
		 get { } //Length: 70
	}

	public float OriginYaw
	{
		 get { } //Length: 70
	}

	public long StartTs
	{
		 get { } //Length: 70
	}

	public TurningModel(IPrimitiveData<Int64> turningStartTs, IPrimitiveData<Boolean> turningToLeftSide, IPrimitiveData<Single> turningOriginYaw) { }

	public bool get_InProcessState() { }

	public bool get_IsLeftSide() { }

	public float get_OriginYaw() { }

	public long get_StartTs() { }

	public bool InProcess(long now, long duration) { }

	private void Set(long now, bool isLeftSide, float originYaw) { }

	public void SetYaw(float originYaw) { }

	public void Start(long now, bool isLeftSide, float originYaw) { }

	public void Stop() { }

}

