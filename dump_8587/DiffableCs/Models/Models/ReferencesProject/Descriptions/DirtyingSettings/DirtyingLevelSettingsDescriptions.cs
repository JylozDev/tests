namespace Models.ReferencesProject.Descriptions.DirtyingSettings;

public static class DirtyingLevelSettingsDescriptions
{
	private static readonly Enum<DirtyingLevelSettings> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly DirtyingLevelSettings <Default>k__BackingField; //Field offset: 0x8
	public static readonly DirtyingLevelSettings City; //Field offset: 0x10
	public static readonly DirtyingLevelSettings Desert; //Field offset: 0x18

	public static DirtyingLevelSettings Default
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ReadOnlyEnum<DirtyingLevelSettings> Enum
	{
		 get { } //Length: 78
	}

	private static DirtyingLevelSettingsDescriptions() { }

	[CompilerGenerated]
	public static DirtyingLevelSettings get_Default() { }

	public static ReadOnlyEnum<DirtyingLevelSettings> get_Enum() { }

	private static DirtyingLevelSettings New(string id, Dictionary<Byte, DirtySurfaceModifiers> vehicleDirtyingModifiers, Dictionary<Byte, DirtySurfaceModifiers> characterDirtyingModifiers) { }

}

