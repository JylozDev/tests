namespace UnityEngine.AdaptivePerformance.Provider;

public struct PerformanceDataRecord
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Feature <ChangeFlags>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private float <TemperatureLevel>k__BackingField; //Field offset: 0x4
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private float <TemperatureTrend>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private WarningLevel <WarningLevel>k__BackingField; //Field offset: 0xC
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private int <CpuPerformanceLevel>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private int <GpuPerformanceLevel>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool <PerformanceLevelControlAvailable>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private float <CpuFrameTime>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private float <GpuFrameTime>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private float <OverallFrameTime>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool <CpuPerformanceBoost>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool <GpuPerformanceBoost>k__BackingField; //Field offset: 0x29
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private ClusterInfo <ClusterInfo>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private PerformanceMode <PerformanceMode>k__BackingField; //Field offset: 0x38

	public Feature ChangeFlags
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 3
		[CompilerGenerated]
		 set { } //Length: 3
	}

	public ClusterInfo ClusterInfo
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 19
	}

	public float CpuFrameTime
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 6
	}

	public bool CpuPerformanceBoost
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int CpuPerformanceLevel
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 95
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public float GpuFrameTime
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 6
	}

	public bool GpuPerformanceBoost
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int GpuPerformanceLevel
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public float OverallFrameTime
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 6
	}

	public bool PerformanceLevelControlAvailable
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public PerformanceMode PerformanceMode
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
	}

	public float TemperatureLevel
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public float TemperatureTrend
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public WarningLevel WarningLevel
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
	}

	[CompilerGenerated]
	[IsReadOnly]
	public Feature get_ChangeFlags() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ClusterInfo get_ClusterInfo() { }

	[CompilerGenerated]
	[IsReadOnly]
	public float get_CpuFrameTime() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_CpuPerformanceBoost() { }

	[CompilerGenerated]
	[IsReadOnly]
	public int get_CpuPerformanceLevel() { }

	[CompilerGenerated]
	[IsReadOnly]
	public float get_GpuFrameTime() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_GpuPerformanceBoost() { }

	[CompilerGenerated]
	[IsReadOnly]
	public int get_GpuPerformanceLevel() { }

	[CompilerGenerated]
	[IsReadOnly]
	public float get_OverallFrameTime() { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_PerformanceLevelControlAvailable() { }

	[CompilerGenerated]
	[IsReadOnly]
	public PerformanceMode get_PerformanceMode() { }

	[CompilerGenerated]
	[IsReadOnly]
	public float get_TemperatureLevel() { }

	[CompilerGenerated]
	[IsReadOnly]
	public float get_TemperatureTrend() { }

	[CompilerGenerated]
	[IsReadOnly]
	public WarningLevel get_WarningLevel() { }

	[CompilerGenerated]
	public void set_ChangeFlags(Feature value) { }

	[CompilerGenerated]
	public void set_CpuPerformanceBoost(bool value) { }

	[CompilerGenerated]
	public void set_CpuPerformanceLevel(int value) { }

	[CompilerGenerated]
	public void set_GpuPerformanceBoost(bool value) { }

	[CompilerGenerated]
	public void set_GpuPerformanceLevel(int value) { }

	[CompilerGenerated]
	public void set_PerformanceLevelControlAvailable(bool value) { }

	[CompilerGenerated]
	public void set_TemperatureLevel(float value) { }

	[CompilerGenerated]
	public void set_TemperatureTrend(float value) { }

}

