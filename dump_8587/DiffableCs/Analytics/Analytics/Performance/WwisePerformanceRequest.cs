namespace Analytics.Performance;

public class WwisePerformanceRequest : AnalyticsRequest
{
	[CompilerGenerated]
	private readonly string <Location>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly float <TotalCpuAvg>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly float <TotalCpuMax>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	private readonly float <PluginCpuAvg>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly float <PluginCpuMax>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	private readonly float <PhysicalVoicesAvg>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly uint <PhysicalVoicesMax>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	private readonly float <VirtualVoicesAvg>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly uint <VirtualVoicesMax>k__BackingField; //Field offset: 0x5C
	[CompilerGenerated]
	private readonly float <TotalVoicesAvg>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly uint <TotalVoicesMax>k__BackingField; //Field offset: 0x64
	[CompilerGenerated]
	private readonly float <ActiveEventsAvg>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly uint <ActiveEventsMax>k__BackingField; //Field offset: 0x6C

	[JsonPropertyName("active_events_avg")]
	public float ActiveEventsAvg
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	[JsonPropertyName("active_events_max")]
	public uint ActiveEventsMax
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[JsonPropertyName("location")]
	public string Location
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[JsonPropertyName("physical_voices_avg")]
	public float PhysicalVoicesAvg
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	[JsonPropertyName("physical_voices_max")]
	public uint PhysicalVoicesMax
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[JsonPropertyName("plugin_cpu_avg")]
	public float PluginCpuAvg
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	[JsonPropertyName("plugin_cpu_max")]
	public float PluginCpuMax
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	[JsonPropertyName("total_cpu_avg")]
	public float TotalCpuAvg
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	[JsonPropertyName("total_cpu_max")]
	public float TotalCpuMax
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	[JsonPropertyName("total_voices_avg")]
	public float TotalVoicesAvg
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	[JsonPropertyName("total_voices_max")]
	public uint TotalVoicesMax
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[JsonPropertyName("virtual_voices_avg")]
	public float VirtualVoicesAvg
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	[JsonPropertyName("virtual_voices_max")]
	public uint VirtualVoicesMax
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public WwisePerformanceRequest() { }

	[CompilerGenerated]
	public float get_ActiveEventsAvg() { }

	[CompilerGenerated]
	public uint get_ActiveEventsMax() { }

	[CompilerGenerated]
	public string get_Location() { }

	[CompilerGenerated]
	public float get_PhysicalVoicesAvg() { }

	[CompilerGenerated]
	public uint get_PhysicalVoicesMax() { }

	[CompilerGenerated]
	public float get_PluginCpuAvg() { }

	[CompilerGenerated]
	public float get_PluginCpuMax() { }

	[CompilerGenerated]
	public float get_TotalCpuAvg() { }

	[CompilerGenerated]
	public float get_TotalCpuMax() { }

	[CompilerGenerated]
	public float get_TotalVoicesAvg() { }

	[CompilerGenerated]
	public uint get_TotalVoicesMax() { }

	[CompilerGenerated]
	public float get_VirtualVoicesAvg() { }

	[CompilerGenerated]
	public uint get_VirtualVoicesMax() { }

	public virtual JsonTypeInfo GetJsonTypeInfo() { }

	[CompilerGenerated]
	public void set_ActiveEventsAvg(float value) { }

	[CompilerGenerated]
	public void set_ActiveEventsMax(uint value) { }

	[CompilerGenerated]
	public void set_Location(string value) { }

	[CompilerGenerated]
	public void set_PhysicalVoicesAvg(float value) { }

	[CompilerGenerated]
	public void set_PhysicalVoicesMax(uint value) { }

	[CompilerGenerated]
	public void set_PluginCpuAvg(float value) { }

	[CompilerGenerated]
	public void set_PluginCpuMax(float value) { }

	[CompilerGenerated]
	public void set_TotalCpuAvg(float value) { }

	[CompilerGenerated]
	public void set_TotalCpuMax(float value) { }

	[CompilerGenerated]
	public void set_TotalVoicesAvg(float value) { }

	[CompilerGenerated]
	public void set_TotalVoicesMax(uint value) { }

	[CompilerGenerated]
	public void set_VirtualVoicesAvg(float value) { }

	[CompilerGenerated]
	public void set_VirtualVoicesMax(uint value) { }

}

