namespace Models.References.Location;

[BinarySerializable]
public class LocationEnterGroupDescription
{
	[CompilerGenerated]
	private readonly IReadOnlyList<LocationEnterPoint> <Enters>k__BackingField; //Field offset: 0x10

	public IReadOnlyList<LocationEnterPoint> Enters
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationEnterGroupDescription(IReadOnlyList<LocationEnterPoint> enters) { }

	[CompilerGenerated]
	public IReadOnlyList<LocationEnterPoint> get_Enters() { }

	public static LocationEnterGroupDescription New(LocationEnterPoint item0, LocationEnterPoint item1, LocationEnterPoint item2) { }

	public static LocationEnterGroupDescription New(LocationEnterPoint item0) { }

}

