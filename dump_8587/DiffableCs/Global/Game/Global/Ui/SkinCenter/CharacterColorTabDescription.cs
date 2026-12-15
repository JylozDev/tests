namespace Game.Global.UI.SkinCenter;

public class CharacterColorTabDescription : EnumItem
{
	private static readonly Enum<CharacterColorTabDescription> _enum; //Field offset: 0x0
	public static readonly CharacterColorTabDescription HairColor; //Field offset: 0x8
	public static readonly CharacterColorTabDescription HairExtraColor; //Field offset: 0x10
	public static readonly CharacterColorTabDescription BeardColor; //Field offset: 0x18
	public static readonly CharacterColorTabDescription BeardExtraColor; //Field offset: 0x20
	public static readonly CharacterColorTabDescription SkinColor; //Field offset: 0x28
	public static readonly CharacterColorTabDescription EyeColor; //Field offset: 0x30
	public static readonly CharacterColorTabDescription FHairColor; //Field offset: 0x38
	public static readonly CharacterColorTabDescription FHairExtraColor; //Field offset: 0x40
	public static readonly CharacterColorTabDescription FSkinColor; //Field offset: 0x48
	public static readonly CharacterColorTabDescription FEyeColor; //Field offset: 0x50
	public static readonly CharacterColorTabDescription FMakeupEyeColor; //Field offset: 0x58
	public static readonly CharacterColorTabDescription FMakeupLipColor; //Field offset: 0x60
	public static readonly CharacterColorTabDescription EyebrowsColor; //Field offset: 0x68
	public static readonly CharacterColorTabDescription FEyebrowsColor; //Field offset: 0x70

	public static ReadOnlyEnum<CharacterColorTabDescription> Enum
	{
		 get { } //Length: 78
	}

	private static CharacterColorTabDescription() { }

	private CharacterColorTabDescription(string id) { }

	public static ReadOnlyEnum<CharacterColorTabDescription> get_Enum() { }

}

