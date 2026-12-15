namespace Game.Global.UI.SkinCenter;

public class CharacterTabDescription : EnumItem
{
	private static readonly Enum<CharacterTabDescription> _enum; //Field offset: 0x0
	public static readonly CharacterTabDescription Head; //Field offset: 0x8
	public static readonly CharacterTabDescription Hair; //Field offset: 0x10
	public static readonly CharacterTabDescription Beard; //Field offset: 0x18
	public static readonly CharacterTabDescription Mark; //Field offset: 0x20
	public static readonly CharacterTabDescription Tattoo; //Field offset: 0x28
	public static readonly CharacterTabDescription Body; //Field offset: 0x30
	public static readonly CharacterTabDescription Mask; //Field offset: 0x38
	public static readonly CharacterTabDescription Bag; //Field offset: 0x40
	public static readonly CharacterTabDescription Keychain; //Field offset: 0x48
	public static readonly CharacterTabDescription FHead; //Field offset: 0x50
	public static readonly CharacterTabDescription FHair; //Field offset: 0x58
	public static readonly CharacterTabDescription FMakeup; //Field offset: 0x60
	public static readonly CharacterTabDescription FMark; //Field offset: 0x68
	public static readonly CharacterTabDescription FTattoo; //Field offset: 0x70
	public static readonly CharacterTabDescription FBody; //Field offset: 0x78
	public static readonly CharacterTabDescription FMask; //Field offset: 0x80
	public static readonly CharacterTabDescription FBag; //Field offset: 0x88
	public static readonly CharacterTabDescription FKeychain; //Field offset: 0x90
	public static readonly Dictionary<CharacterTabDescription, CharacterTabDescription> GenderPairs; //Field offset: 0x98
	[CompilerGenerated]
	private readonly SkinCenterCharacterType <Type>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly CharacterSexDescription <SexDescription>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly SkinCenterCameraType <CameraType>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly bool <HasInfoView>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private readonly CharacterColorTabDescription <PrimaryColor>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly CharacterColorTabDescription <SecondaryColor>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly CharacterColorTabDescription <TertiaryColor>k__BackingField; //Field offset: 0x48

	public SkinCenterCameraType CameraType
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public static ReadOnlyEnum<CharacterTabDescription> Enum
	{
		 get { } //Length: 78
	}

	public bool HasColor
	{
		 get { } //Length: 26
	}

	public bool HasInfoView
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CharacterColorTabDescription PrimaryColor
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CharacterColorTabDescription SecondaryColor
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CharacterSexDescription SexDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CharacterColorTabDescription TertiaryColor
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public SkinCenterCharacterType Type
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	private static CharacterTabDescription() { }

	private CharacterTabDescription(string id, SkinCenterCharacterType type, CharacterSexDescription sexDescription, SkinCenterCameraType cameraType, bool hasInfoView, CharacterColorTabDescription primaryColor = null, CharacterColorTabDescription secondaryColor = null, CharacterColorTabDescription tertiaryColor = null) { }

	[CompilerGenerated]
	public SkinCenterCameraType get_CameraType() { }

	public static ReadOnlyEnum<CharacterTabDescription> get_Enum() { }

	public bool get_HasColor() { }

	[CompilerGenerated]
	public bool get_HasInfoView() { }

	[CompilerGenerated]
	public CharacterColorTabDescription get_PrimaryColor() { }

	[CompilerGenerated]
	public CharacterColorTabDescription get_SecondaryColor() { }

	[CompilerGenerated]
	public CharacterSexDescription get_SexDescription() { }

	[CompilerGenerated]
	public CharacterColorTabDescription get_TertiaryColor() { }

	[CompilerGenerated]
	public SkinCenterCharacterType get_Type() { }

}

