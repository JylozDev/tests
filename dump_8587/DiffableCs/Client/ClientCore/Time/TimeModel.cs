namespace ClientCore.Time;

public class TimeModel
{
	public const float ValueInTimeChangeSpeed = 0,5; //Field offset: 0x0
	public const long EmptyInputTickIndex = -1; //Field offset: 0x0
	[CompilerGenerated]
	private readonly int <ServerTickPeriod>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly ClientServerShiftModel <ShiftModel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly ITimeInitArgsModel <InitArgsModel>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly ITimeUpdateEventsModel <UpdateEventsModel>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly ITimeInputEventsModel <InputEventsModel>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly ITimeBufferModel <InputTimeBufferModel>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly ITimeBufferModel <UpdateTimeBufferModel>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly ISmoothValue <RttSmoothValue>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private long <ServerStartTs>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly ISetNow <ServerNow>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly ISetNow <SimulatedNow>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly ISetNow <PlayerNow>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private long <LastServerUpdateTs>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private long <LastGuaranteedDeliveredInputTick>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private long <LastPlayerTickIndex>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private bool <IsNewPlayerTick>k__BackingField; //Field offset: 0x88

	public ITimeInitArgsModel InitArgsModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ITimeInputEventsModel InputEventsModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ITimeBufferModel InputTimeBufferModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsNewPlayerTick
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public long LastGuaranteedDeliveredInputTick
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public long LastPlayerTickIndex
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public long LastServerUpdateTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public ISetNow PlayerNow
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long PlayerTickIndex
	{
		 get { } //Length: 104
	}

	public ISmoothValue RttSmoothValue
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ISetNow ServerNow
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long ServerStartTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public int ServerTickPeriod
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public ClientServerShiftModel ShiftModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ISetNow SimulatedNow
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long SimulatedTickIndex
	{
		 get { } //Length: 104
	}

	public ITimeUpdateEventsModel UpdateEventsModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ITimeBufferModel UpdateTimeBufferModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public TimeModel(INow now, int serverTickPeriod) { }

	[CompilerGenerated]
	public ITimeInitArgsModel get_InitArgsModel() { }

	[CompilerGenerated]
	public ITimeInputEventsModel get_InputEventsModel() { }

	[CompilerGenerated]
	public ITimeBufferModel get_InputTimeBufferModel() { }

	[CompilerGenerated]
	public bool get_IsNewPlayerTick() { }

	[CompilerGenerated]
	public long get_LastGuaranteedDeliveredInputTick() { }

	[CompilerGenerated]
	public long get_LastPlayerTickIndex() { }

	[CompilerGenerated]
	public long get_LastServerUpdateTs() { }

	[CompilerGenerated]
	public ISetNow get_PlayerNow() { }

	public long get_PlayerTickIndex() { }

	[CompilerGenerated]
	public ISmoothValue get_RttSmoothValue() { }

	[CompilerGenerated]
	public ISetNow get_ServerNow() { }

	[CompilerGenerated]
	public long get_ServerStartTs() { }

	[CompilerGenerated]
	public int get_ServerTickPeriod() { }

	[CompilerGenerated]
	public ClientServerShiftModel get_ShiftModel() { }

	[CompilerGenerated]
	public ISetNow get_SimulatedNow() { }

	public long get_SimulatedTickIndex() { }

	[CompilerGenerated]
	public ITimeUpdateEventsModel get_UpdateEventsModel() { }

	[CompilerGenerated]
	public ITimeBufferModel get_UpdateTimeBufferModel() { }

	public long GetIndexRollback() { }

	public long GetTickIndexByTs(long ts) { }

	public long GetTickStartTs(long tickIndex) { }

	[CompilerGenerated]
	public void set_IsNewPlayerTick(bool value) { }

	[CompilerGenerated]
	public void set_LastGuaranteedDeliveredInputTick(long value) { }

	[CompilerGenerated]
	public void set_LastPlayerTickIndex(long value) { }

	[CompilerGenerated]
	public void set_LastServerUpdateTs(long value) { }

	[CompilerGenerated]
	public void set_ServerStartTs(long value) { }

}

