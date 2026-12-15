namespace DevToDev.Analytics.ABTest;

public class DTDRemoteConfigValue
{
	[CompilerGenerated]
	private object <Value>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private DTDRemoteConfigSource <Source>k__BackingField; //Field offset: 0x18

	[JsonProperty("source")]
	public private DTDRemoteConfigSource Source
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 5
	}

	[JsonProperty("value")]
	internal object Value
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	[JsonConstructor]
	internal DTDRemoteConfigValue(object value, DTDRemoteConfigSource source) { }

	internal DTDRemoteConfigValue() { }

	public bool BoolValue() { }

	public DTDRemoteConfigValue Clone() { }

	public double DoubleValue() { }

	public float FloatValue() { }

	[CompilerGenerated]
	public DTDRemoteConfigSource get_Source() { }

	[CompilerGenerated]
	internal object get_Value() { }

	public int IntValue() { }

	public long LongValue() { }

	[CompilerGenerated]
	private void set_Source(DTDRemoteConfigSource value) { }

	[CompilerGenerated]
	internal void set_Value(object value) { }

	public string StringValue() { }

	public virtual string ToString() { }

}

