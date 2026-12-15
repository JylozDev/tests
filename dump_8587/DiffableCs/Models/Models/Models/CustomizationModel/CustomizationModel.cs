namespace Models.Models.CustomizationModel;

public class CustomizationModel : ICustomizationModel, ISexModel
{
	private readonly CustomizationData _customizationData; //Field offset: 0x10

	public override CharacterBagDescription Bag
	{
		 get { } //Length: 79
	}

	public override CharacterBeardDescription Beard
	{
		 get { } //Length: 79
	}

	public override CharacterHairColorDescription BeardColor
	{
		 get { } //Length: 79
	}

	public override CharacterHairColorDescription BeardExtraColor
	{
		 get { } //Length: 79
	}

	public override CharacterBodyDescription Body
	{
		 get { } //Length: 79
	}

	public override CharacterHairColorDescription EyebrowsColor
	{
		 get { } //Length: 79
	}

	public override CharacterEyeColorDescription EyeColor
	{
		 get { } //Length: 82
	}

	public override CharacterBagDescription FBag
	{
		 get { } //Length: 82
	}

	public override CharacterFBodyDescription FBody
	{
		 get { } //Length: 82
	}

	public override CharacterHairColorDescription FEyebrowsColor
	{
		 get { } //Length: 82
	}

	public override CharacterEyeColorDescription FEyeColor
	{
		 get { } //Length: 82
	}

	public override CharacterFHairDescription FHair
	{
		 get { } //Length: 82
	}

	public override CharacterHairColorDescription FHairColor
	{
		 get { } //Length: 82
	}

	public override CharacterHairColorDescription FHairExtraColor
	{
		 get { } //Length: 82
	}

	public override CharacterFHeadDescription FHead
	{
		 get { } //Length: 82
	}

	public override CharacterKeychainDescription FKeychain
	{
		 get { } //Length: 82
	}

	public override CharacterFMakeupDescription FMakeup
	{
		 get { } //Length: 82
	}

	public override CharacterFMakeupEyeColorDescription FMakeupEyeColor
	{
		 get { } //Length: 82
	}

	public override CharacterFMakeupLipColorDescription FMakeupLipColor
	{
		 get { } //Length: 82
	}

	public override CharacterFMarkDescription FMark
	{
		 get { } //Length: 82
	}

	public override CharacterMaskDescription FMask
	{
		 get { } //Length: 82
	}

	public override CharacterSkinColorDescription FSkinColor
	{
		 get { } //Length: 82
	}

	public override TattooDescription FTattoo
	{
		 get { } //Length: 82
	}

	public override int FTattooGrade
	{
		 get { } //Length: 82
	}

	public override CharacterHairDescription Hair
	{
		 get { } //Length: 79
	}

	public override CharacterHairColorDescription HairColor
	{
		 get { } //Length: 79
	}

	public override CharacterHairColorDescription HairExtraColor
	{
		 get { } //Length: 79
	}

	public override CharacterHeadDescription Head
	{
		 get { } //Length: 79
	}

	public override bool IsShowMaskEnabled
	{
		 get { } //Length: 82
	}

	public override CharacterKeychainDescription Keychain
	{
		 get { } //Length: 82
	}

	public override CharacterMarkDescription Mark
	{
		 get { } //Length: 82
	}

	public override CharacterMaskDescription Mask
	{
		 get { } //Length: 82
	}

	public override CharacterSexDescription Sex
	{
		 get { } //Length: 79
	}

	public override CharacterSkinColorDescription SkinColor
	{
		 get { } //Length: 79
	}

	public override TattooDescription Tattoo
	{
		 get { } //Length: 82
	}

	public override int TattooGrade
	{
		 get { } //Length: 82
	}

	public CustomizationModel(CustomizationData customizationData) { }

	public override void ChangeShowMask() { }

	public override void Clear() { }

	public override CharacterBagDescription get_Bag() { }

	public override CharacterBeardDescription get_Beard() { }

	public override CharacterHairColorDescription get_BeardColor() { }

	public override CharacterHairColorDescription get_BeardExtraColor() { }

	public override CharacterBodyDescription get_Body() { }

	public override CharacterHairColorDescription get_EyebrowsColor() { }

	public override CharacterEyeColorDescription get_EyeColor() { }

	public override CharacterBagDescription get_FBag() { }

	public override CharacterFBodyDescription get_FBody() { }

	public override CharacterHairColorDescription get_FEyebrowsColor() { }

	public override CharacterEyeColorDescription get_FEyeColor() { }

	public override CharacterFHairDescription get_FHair() { }

	public override CharacterHairColorDescription get_FHairColor() { }

	public override CharacterHairColorDescription get_FHairExtraColor() { }

	public override CharacterFHeadDescription get_FHead() { }

	public override CharacterKeychainDescription get_FKeychain() { }

	public override CharacterFMakeupDescription get_FMakeup() { }

	public override CharacterFMakeupEyeColorDescription get_FMakeupEyeColor() { }

	public override CharacterFMakeupLipColorDescription get_FMakeupLipColor() { }

	public override CharacterFMarkDescription get_FMark() { }

	public override CharacterMaskDescription get_FMask() { }

	public override CharacterSkinColorDescription get_FSkinColor() { }

	public override TattooDescription get_FTattoo() { }

	public override int get_FTattooGrade() { }

	public override CharacterHairDescription get_Hair() { }

	public override CharacterHairColorDescription get_HairColor() { }

	public override CharacterHairColorDescription get_HairExtraColor() { }

	public override CharacterHeadDescription get_Head() { }

	public override bool get_IsShowMaskEnabled() { }

	public override CharacterKeychainDescription get_Keychain() { }

	public override CharacterMarkDescription get_Mark() { }

	public override CharacterMaskDescription get_Mask() { }

	public override CharacterSexDescription get_Sex() { }

	public override CharacterSkinColorDescription get_SkinColor() { }

	public override TattooDescription get_Tattoo() { }

	public override int get_TattooGrade() { }

	public override CustomizationInfo GetInfo() { }

	private int GetTattooGrade(TattoosModel tattoosModel, TattooDescription tattooDescription) { }

	public override void Set(CustomizationInfo info, TattoosModel tattoosModel) { }

	private void Set(CharacterSexDescription sex, CharacterBeardDescription beard, CharacterBodyDescription body, CharacterHairDescription hair, CharacterHeadDescription head, CharacterHairColorDescription hairColor, CharacterHairColorDescription hairExtraColor, CharacterHairColorDescription eyebrowsColor, CharacterHairColorDescription beardColor, CharacterHairColorDescription beardExtraColor, CharacterSkinColorDescription skinColor, CharacterBagDescription bag, CharacterMaskDescription mask, CharacterEyeColorDescription eyeColor, CharacterMarkDescription mark, CharacterKeychainDescription keychain, TattooDescription tattoo, int tattooGrade, CharacterFBodyDescription fBody, CharacterFHairDescription fHair, CharacterFHeadDescription fHead, CharacterHairColorDescription fHairColor, CharacterHairColorDescription fHairExtraColor, CharacterHairColorDescription fEyebrowsColor, CharacterSkinColorDescription fSkinColor, CharacterBagDescription fBag, CharacterEyeColorDescription fEyeColor, CharacterFMakeupDescription fMakeup, CharacterFMakeupEyeColorDescription fMakeupEyeColor, CharacterFMakeupLipColorDescription fMakeupLipColor, CharacterFMarkDescription fMark, CharacterKeychainDescription fKeychain, CharacterMaskDescription fMask, TattooDescription fTattoo, int fTattooGrade) { }

	public override void SetDefault(CharacterSexDescription sexDescription) { }

	public override void SetTattoo(TattooDescription description, int grade) { }

	private void UpdateTattooGrade(TattoosModel tattoosModel, IPrimitiveData<TattooDescription> tattooData, IPrimitiveData<Int32> tattooGradeData) { }

	public override void UpdateTattooGrades(TattoosModel tattoosModel) { }

}

