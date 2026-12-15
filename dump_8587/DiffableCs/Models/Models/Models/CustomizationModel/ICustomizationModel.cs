namespace Models.Models.CustomizationModel;

public interface ICustomizationModel : ISexModel
{

	public CharacterBagDescription Bag
	{
		 get { } //Length: 0
	}

	public CharacterBeardDescription Beard
	{
		 get { } //Length: 0
	}

	public CharacterHairColorDescription BeardColor
	{
		 get { } //Length: 0
	}

	public CharacterHairColorDescription BeardExtraColor
	{
		 get { } //Length: 0
	}

	public CharacterBodyDescription Body
	{
		 get { } //Length: 0
	}

	public CharacterHairColorDescription EyebrowsColor
	{
		 get { } //Length: 0
	}

	public CharacterEyeColorDescription EyeColor
	{
		 get { } //Length: 0
	}

	public CharacterBagDescription FBag
	{
		 get { } //Length: 0
	}

	public CharacterFBodyDescription FBody
	{
		 get { } //Length: 0
	}

	public CharacterHairColorDescription FEyebrowsColor
	{
		 get { } //Length: 0
	}

	public CharacterEyeColorDescription FEyeColor
	{
		 get { } //Length: 0
	}

	public CharacterFHairDescription FHair
	{
		 get { } //Length: 0
	}

	public CharacterHairColorDescription FHairColor
	{
		 get { } //Length: 0
	}

	public CharacterHairColorDescription FHairExtraColor
	{
		 get { } //Length: 0
	}

	public CharacterFHeadDescription FHead
	{
		 get { } //Length: 0
	}

	public CharacterKeychainDescription FKeychain
	{
		 get { } //Length: 0
	}

	public CharacterFMakeupDescription FMakeup
	{
		 get { } //Length: 0
	}

	public CharacterFMakeupEyeColorDescription FMakeupEyeColor
	{
		 get { } //Length: 0
	}

	public CharacterFMakeupLipColorDescription FMakeupLipColor
	{
		 get { } //Length: 0
	}

	public CharacterFMarkDescription FMark
	{
		 get { } //Length: 0
	}

	public CharacterMaskDescription FMask
	{
		 get { } //Length: 0
	}

	public CharacterSkinColorDescription FSkinColor
	{
		 get { } //Length: 0
	}

	public TattooDescription FTattoo
	{
		 get { } //Length: 0
	}

	public int FTattooGrade
	{
		 get { } //Length: 0
	}

	public CharacterHairDescription Hair
	{
		 get { } //Length: 0
	}

	public CharacterHairColorDescription HairColor
	{
		 get { } //Length: 0
	}

	public CharacterHairColorDescription HairExtraColor
	{
		 get { } //Length: 0
	}

	public CharacterHeadDescription Head
	{
		 get { } //Length: 0
	}

	public bool IsShowMaskEnabled
	{
		 get { } //Length: 0
	}

	public CharacterKeychainDescription Keychain
	{
		 get { } //Length: 0
	}

	public CharacterMarkDescription Mark
	{
		 get { } //Length: 0
	}

	public CharacterMaskDescription Mask
	{
		 get { } //Length: 0
	}

	public CharacterSkinColorDescription SkinColor
	{
		 get { } //Length: 0
	}

	public TattooDescription Tattoo
	{
		 get { } //Length: 0
	}

	public int TattooGrade
	{
		 get { } //Length: 0
	}

	public void ChangeShowMask() { }

	public void Clear() { }

	public CharacterBagDescription get_Bag() { }

	public CharacterBeardDescription get_Beard() { }

	public CharacterHairColorDescription get_BeardColor() { }

	public CharacterHairColorDescription get_BeardExtraColor() { }

	public CharacterBodyDescription get_Body() { }

	public CharacterHairColorDescription get_EyebrowsColor() { }

	public CharacterEyeColorDescription get_EyeColor() { }

	public CharacterBagDescription get_FBag() { }

	public CharacterFBodyDescription get_FBody() { }

	public CharacterHairColorDescription get_FEyebrowsColor() { }

	public CharacterEyeColorDescription get_FEyeColor() { }

	public CharacterFHairDescription get_FHair() { }

	public CharacterHairColorDescription get_FHairColor() { }

	public CharacterHairColorDescription get_FHairExtraColor() { }

	public CharacterFHeadDescription get_FHead() { }

	public CharacterKeychainDescription get_FKeychain() { }

	public CharacterFMakeupDescription get_FMakeup() { }

	public CharacterFMakeupEyeColorDescription get_FMakeupEyeColor() { }

	public CharacterFMakeupLipColorDescription get_FMakeupLipColor() { }

	public CharacterFMarkDescription get_FMark() { }

	public CharacterMaskDescription get_FMask() { }

	public CharacterSkinColorDescription get_FSkinColor() { }

	public TattooDescription get_FTattoo() { }

	public int get_FTattooGrade() { }

	public CharacterHairDescription get_Hair() { }

	public CharacterHairColorDescription get_HairColor() { }

	public CharacterHairColorDescription get_HairExtraColor() { }

	public CharacterHeadDescription get_Head() { }

	public bool get_IsShowMaskEnabled() { }

	public CharacterKeychainDescription get_Keychain() { }

	public CharacterMarkDescription get_Mark() { }

	public CharacterMaskDescription get_Mask() { }

	public CharacterSkinColorDescription get_SkinColor() { }

	public TattooDescription get_Tattoo() { }

	public int get_TattooGrade() { }

	public CustomizationInfo GetInfo() { }

	public void Set(CustomizationInfo info, TattoosModel tattoosModel) { }

	public void SetDefault(CharacterSexDescription sexDescription) { }

	public void SetTattoo(TattooDescription description, int grade) { }

	public void UpdateTattooGrades(TattoosModel tattoosModel) { }

}

