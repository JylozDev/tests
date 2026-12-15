namespace Utils.CustomLoggers;

[IsReadOnly]
public struct LogEnrichment
{
	[CompilerGenerated]
	private readonly String[] <Fingerprints>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private readonly Dictionary<String, Object> <Parameters>k__BackingField; //Field offset: 0x8

	public String[] Fingerprints
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public Dictionary<String, Object> Parameters
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LogEnrichment(String[] fingerprints) { }

	public LogEnrichment(ValueTuple<String, Object>[] parameters) { }

	public LogEnrichment(String[] fingerprints, ValueTuple<String, Object>[] parameters) { }

	[CompilerGenerated]
	public String[] get_Fingerprints() { }

	[CompilerGenerated]
	public Dictionary<String, Object> get_Parameters() { }

}

