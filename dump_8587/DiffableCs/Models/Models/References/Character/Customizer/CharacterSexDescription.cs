namespace Models.References.Character.Customizer;

public class CharacterSexDescription : EnumItem
{
	private static readonly Enum<CharacterSexDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly CharacterSexDescription <Male>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly CharacterSexDescription <Female>k__BackingField; //Field offset: 0x10

	public static ReadOnlyEnum<CharacterSexDescription> Enum
	{
		 get { } //Length: 78
	}

	public static CharacterSexDescription Female
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static CharacterSexDescription Male
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static CharacterSexDescription() { }

	public CharacterSexDescription(string id) { }

	public static ReadOnlyEnum<CharacterSexDescription> get_Enum() { }

	[CompilerGenerated]
	public static CharacterSexDescription get_Female() { }

	[CompilerGenerated]
	public static CharacterSexDescription get_Male() { }

}

