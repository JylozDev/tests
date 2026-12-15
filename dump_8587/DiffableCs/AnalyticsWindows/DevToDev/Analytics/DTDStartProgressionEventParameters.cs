namespace DevToDev.Analytics;

public class DTDStartProgressionEventParameters
{
	[CompilerGenerated]
	private Nullable<Int32> <Difficulty>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private string <Source>k__BackingField; //Field offset: 0x18

	[JsonProperty("difficulty")]
	public Nullable<Int32> Difficulty
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	[JsonProperty("source")]
	public string Source
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public DTDStartProgressionEventParameters() { }

	internal DTDStartProgressionEventParameters Clone() { }

	[CompilerGenerated]
	public Nullable<Int32> get_Difficulty() { }

	[CompilerGenerated]
	public string get_Source() { }

	[CompilerGenerated]
	public void set_Difficulty(Nullable<Int32> value) { }

	[CompilerGenerated]
	public void set_Source(string value) { }

	public virtual string ToString() { }

}

