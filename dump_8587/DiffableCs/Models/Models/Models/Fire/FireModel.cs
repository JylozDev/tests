namespace Models.Models.Fire;

public class FireModel
{
	private readonly IPrimitiveData<Boolean> _isFiring; //Field offset: 0x10
	private readonly IPrimitiveData<Int64> _shotEndTs; //Field offset: 0x18
	[CompilerGenerated]
	private int <ShotTimeOffset>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private int <ShotSimulatedTimeOffset>k__BackingField; //Field offset: 0x24

	public bool IsInProcess
	{
		 get { } //Length: 70
	}

	public long ShotEndTs
	{
		 get { } //Length: 70
		 set { } //Length: 73
	}

	public int ShotSimulatedTimeOffset
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int ShotTimeOffset
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public FireModel(IPrimitiveData<Boolean> isFiring, IPrimitiveData<Int64> shotEndTs) { }

	public bool get_IsInProcess() { }

	public long get_ShotEndTs() { }

	[CompilerGenerated]
	public int get_ShotSimulatedTimeOffset() { }

	[CompilerGenerated]
	public int get_ShotTimeOffset() { }

	public void set_ShotEndTs(long value) { }

	[CompilerGenerated]
	public void set_ShotSimulatedTimeOffset(int value) { }

	[CompilerGenerated]
	public void set_ShotTimeOffset(int value) { }

	public void Start() { }

	public void Stop() { }

}

