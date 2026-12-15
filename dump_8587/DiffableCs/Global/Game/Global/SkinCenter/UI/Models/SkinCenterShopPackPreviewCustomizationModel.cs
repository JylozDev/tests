namespace Game.Global.SkinCenter.UI.Models;

public class SkinCenterShopPackPreviewCustomizationModel : ICustomizationModel, ISexModel
{
	private readonly SkinCenterDialogModel _dialogModel; //Field offset: 0x10
	private readonly SkinCenterShopPackPreviewModel _previewModel; //Field offset: 0x18
	private readonly ICustomizationModel _source; //Field offset: 0x20

	public override CharacterBagDescription Bag
	{
		 get { } //Length: 263
	}

	public override CharacterBeardDescription Beard
	{
		 get { } //Length: 70
	}

	public override CharacterHairColorDescription BeardColor
	{
		 get { } //Length: 73
	}

	public override CharacterHairColorDescription BeardExtraColor
	{
		 get { } //Length: 73
	}

	public override CharacterBodyDescription Body
	{
		 get { } //Length: 263
	}

	public override CharacterHairColorDescription EyebrowsColor
	{
		 get { } //Length: 73
	}

	public override CharacterEyeColorDescription EyeColor
	{
		 get { } //Length: 73
	}

	public override CharacterBagDescription FBag
	{
		 get { } //Length: 266
	}

	public override CharacterFBodyDescription FBody
	{
		 get { } //Length: 263
	}

	public override CharacterHairColorDescription FEyebrowsColor
	{
		 get { } //Length: 73
	}

	public override CharacterEyeColorDescription FEyeColor
	{
		 get { } //Length: 73
	}

	public override CharacterFHairDescription FHair
	{
		 get { } //Length: 73
	}

	public override CharacterHairColorDescription FHairColor
	{
		 get { } //Length: 73
	}

	public override CharacterHairColorDescription FHairExtraColor
	{
		 get { } //Length: 73
	}

	public override CharacterFHeadDescription FHead
	{
		 get { } //Length: 73
	}

	public override CharacterKeychainDescription FKeychain
	{
		 get { } //Length: 266
	}

	public override CharacterFMakeupDescription FMakeup
	{
		 get { } //Length: 73
	}

	public override CharacterFMakeupEyeColorDescription FMakeupEyeColor
	{
		 get { } //Length: 73
	}

	public override CharacterFMakeupLipColorDescription FMakeupLipColor
	{
		 get { } //Length: 73
	}

	public override CharacterFMarkDescription FMark
	{
		 get { } //Length: 73
	}

	public override CharacterMaskDescription FMask
	{
		 get { } //Length: 266
	}

	public override CharacterSkinColorDescription FSkinColor
	{
		 get { } //Length: 73
	}

	public override TattooDescription FTattoo
	{
		 get { } //Length: 73
	}

	public override int FTattooGrade
	{
		 get { } //Length: 73
	}

	public override CharacterHairDescription Hair
	{
		 get { } //Length: 73
	}

	public override CharacterHairColorDescription HairColor
	{
		 get { } //Length: 73
	}

	public override CharacterHairColorDescription HairExtraColor
	{
		 get { } //Length: 73
	}

	public override CharacterHeadDescription Head
	{
		 get { } //Length: 73
	}

	public override bool IsShowMaskEnabled
	{
		 get { } //Length: 73
	}

	public override CharacterKeychainDescription Keychain
	{
		 get { } //Length: 263
	}

	public override CharacterMarkDescription Mark
	{
		 get { } //Length: 73
	}

	public override CharacterMaskDescription Mask
	{
		 get { } //Length: 263
	}

	public override CharacterSexDescription Sex
	{
		 get { } //Length: 70
	}

	public override CharacterSkinColorDescription SkinColor
	{
		 get { } //Length: 73
	}

	public override TattooDescription Tattoo
	{
		 get { } //Length: 73
	}

	public override int TattooGrade
	{
		 get { } //Length: 73
	}

	public SkinCenterShopPackPreviewCustomizationModel(SkinCenterDialogModel dialogModel, SkinCenterShopPackPreviewModel previewModel, ICustomizationModel source) { }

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

	public override void Set(CustomizationInfo info, TattoosModel tattoosModel) { }

	public override void SetDefault(CharacterSexDescription sexDescription) { }

	public override void SetTattoo(TattooDescription description, int grade) { }

	private bool TryGetPreviewItem(CharacterTabDescription characterTab, ReadOnlyEnum<T> descriptions, out T value) { }

	public override void UpdateTattooGrades(TattoosModel tattoosModel) { }

}

