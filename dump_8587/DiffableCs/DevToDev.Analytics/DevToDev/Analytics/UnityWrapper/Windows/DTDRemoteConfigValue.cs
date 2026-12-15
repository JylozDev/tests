namespace DevToDev.Analytics.UnityWrapper.Windows;

public class DTDRemoteConfigValue
{
	private object value; //Field offset: 0x10
	private DTDRemoteConfigSource localSource; //Field offset: 0x18

	public bool BoolValue
	{
		 get { } //Length: 769
	}

	public double DoubleValue
	{
		 get { } //Length: 710
	}

	public float FloatValue
	{
		 get { } //Length: 674
	}

	public short Int16Value
	{
		 get { } //Length: 749
	}

	public int Int32Value
	{
		 get { } //Length: 709
	}

	public long Int64Value
	{
		 get { } //Length: 715
	}

	public DTDRemoteConfigSource Source
	{
		 get { } //Length: 5
		 set { } //Length: 5
	}

	public string StringValue
	{
		 get { } //Length: 588
	}

	internal object Value
	{
		internal get { } //Length: 5
		internal set { } //Length: 13
	}

	internal DTDRemoteConfigValue(object value, DTDRemoteConfigSource source) { }

	public bool get_BoolValue() { }

	public double get_DoubleValue() { }

	public float get_FloatValue() { }

	public short get_Int16Value() { }

	public int get_Int32Value() { }

	public long get_Int64Value() { }

	public DTDRemoteConfigSource get_Source() { }

	public string get_StringValue() { }

	internal object get_Value() { }

	public void set_Source(DTDRemoteConfigSource value) { }

	internal void set_Value(object value) { }

	public virtual string ToString() { }

}

