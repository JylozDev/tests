namespace Game.Global.Tattoo.Dialog;

public class TattooUnlockCustomizationModel : ICustomizationModel, ISexModel
{
	private readonly ICustomizationModel _currentCustomization; //Field offset: 0x10
	[CompilerGenerated]
	private CharacterHairDescription <Hair>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private TattooDescription <Tattoo>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private int <TattooGrade>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private CharacterFHairDescription <FHair>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private TattooDescription <FTattoo>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private int <FTattooGrade>k__BackingField; //Field offset: 0x40

	public override CharacterBagDescription Bag
	{
		 get { } //Length: 73
	}

	public override CharacterBeardDescription Beard
	{
		 get { } //Length: 181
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
		 get { } //Length: 188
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
		 get { } //Length: 73
	}

	public override CharacterFBodyDescription FBody
	{
		 get { } //Length: 189
	}

	public override CharacterHairColorDescription FEyebrowsColor
	{
		 get { } //Length: 73
	}

	public override CharacterEyeColorDescription FEyeColor
	{
		 get { } //Length: 73
	}

	public private override CharacterFHairDescription FHair
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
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
		 get { } //Length: 189
	}

	public override CharacterKeychainDescription FKeychain
	{
		 get { } //Length: 73
	}

	public override CharacterFMakeupDescription FMakeup
	{
		 get { } //Length: 189
	}

	public override CharacterFMakeupEyeColorDescription FMakeupEyeColor
	{
		 get { } //Length: 189
	}

	public override CharacterFMakeupLipColorDescription FMakeupLipColor
	{
		 get { } //Length: 189
	}

	public override CharacterFMarkDescription FMark
	{
		 get { } //Length: 189
	}

	public override CharacterMaskDescription FMask
	{
		 get { } //Length: 73
	}

	public override CharacterSkinColorDescription FSkinColor
	{
		 get { } //Length: 73
	}

	public private override TattooDescription FTattoo
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private override int FTattooGrade
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private override CharacterHairDescription Hair
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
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
		 get { } //Length: 189
	}

	public override bool IsShowMaskEnabled
	{
		 get { } //Length: 189
	}

	public override CharacterKeychainDescription Keychain
	{
		 get { } //Length: 73
	}

	public override CharacterMarkDescription Mark
	{
		 get { } //Length: 189
	}

	public override CharacterMaskDescription Mask
	{
		 get { } //Length: 73
	}

	public override CharacterSexDescription Sex
	{
		 get { } //Length: 181
	}

	public override CharacterSkinColorDescription SkinColor
	{
		 get { } //Length: 73
	}

	public private override TattooDescription Tattoo
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private override int TattooGrade
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public TattooUnlockCustomizationModel(ICustomizationModel currentCustomization) { }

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

	[CompilerGenerated]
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

	[CompilerGenerated]
	public override TattooDescription get_FTattoo() { }

	[CompilerGenerated]
	public override int get_FTattooGrade() { }

	[CompilerGenerated]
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

	[CompilerGenerated]
	public override TattooDescription get_Tattoo() { }

	[CompilerGenerated]
	public override int get_TattooGrade() { }

	public override CustomizationInfo GetInfo() { }

	public void HideHair() { }

	public override void Set(CustomizationInfo info, TattoosModel tattoosModel) { }

	[CompilerGenerated]
	private void set_FHair(CharacterFHairDescription value) { }

	[CompilerGenerated]
	private void set_FTattoo(TattooDescription value) { }

	[CompilerGenerated]
	private void set_FTattooGrade(int value) { }

	[CompilerGenerated]
	private void set_Hair(CharacterHairDescription value) { }

	[CompilerGenerated]
	private void set_Tattoo(TattooDescription value) { }

	[CompilerGenerated]
	private void set_TattooGrade(int value) { }

	public override void SetDefault(CharacterSexDescription sexDescription) { }

	public override void SetTattoo(TattooDescription description, int grade) { }

	public override void UpdateTattooGrades(TattoosModel tattoosModel) { }

}

