namespace DevToDev.Core.Internal.Domain.Entities;

internal sealed class LocationEntity
{
	[CompilerGenerated]
	private readonly string <Name>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <Source>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Nullable<Int32> <Difficulty>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly long <StartTimestampInMilliseconds>k__BackingField; //Field offset: 0x28

	public Nullable<Int32> Difficulty
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string Source
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long StartTimestampInMilliseconds
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationEntity(string name, string source, Nullable<Int32> difficulty, long startTimestampInMilliseconds) { }

	[CompilerGenerated]
	public Nullable<Int32> get_Difficulty() { }

	[CompilerGenerated]
	public string get_Name() { }

	[CompilerGenerated]
	public string get_Source() { }

	[CompilerGenerated]
	public long get_StartTimestampInMilliseconds() { }

}

