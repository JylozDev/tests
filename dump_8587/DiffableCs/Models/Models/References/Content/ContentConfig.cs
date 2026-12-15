namespace Models.References.Content;

[BinarySerializable]
public class ContentConfig
{
	[CompilerGenerated]
	private readonly string <LocationStaticGeometryFolderPath>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <LocationRandomStaticGeometryFolderPath>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <MovementAnimationsRelativePath>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly string <EmotionAnimationsRelativePath>k__BackingField; //Field offset: 0x28

	public string EmotionAnimationsRelativePath
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string LocationRandomStaticGeometryFolderPath
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string LocationStaticGeometryFolderPath
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string MovementAnimationsRelativePath
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ContentConfig(string locationStaticGeometryFolderPath, string locationRandomStaticGeometryFolderPath, string movementAnimationsRelativePath, string emotionAnimationsRelativePath) { }

	[CompilerGenerated]
	public string get_EmotionAnimationsRelativePath() { }

	[CompilerGenerated]
	public string get_LocationRandomStaticGeometryFolderPath() { }

	[CompilerGenerated]
	public string get_LocationStaticGeometryFolderPath() { }

	[CompilerGenerated]
	public string get_MovementAnimationsRelativePath() { }

	public string GetRelativePathToLocationRandomStaticGeometryFile(string filename) { }

	public string GetRelativePathToLocationStaticGeometryFile(string filename) { }

}

