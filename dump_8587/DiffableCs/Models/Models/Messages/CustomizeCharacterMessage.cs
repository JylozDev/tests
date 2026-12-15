namespace Models.Messages;

public class CustomizeCharacterMessage : Message
{
	private readonly CustomizeMessageData _customizeMessageData; //Field offset: 0x20

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public CustomizeCharacterMessage(CharacterSexDescription sex, CharacterBeardDescription beard, CharacterBodyDescription body, CharacterHairDescription hair, CharacterHeadDescription head, CharacterHairColorDescription hairColor, CharacterHairColorDescription hairExtraColor, CharacterHairColorDescription eyebrowsColor, CharacterHairColorDescription beardColor, CharacterHairColorDescription beardExtraColor, CharacterSkinColorDescription skinColor, CharacterBagDescription bag, CharacterMaskDescription mask, CharacterEyeColorDescription eyeColor, CharacterMarkDescription mark, CharacterKeychainDescription keychain, TattooDescription tattoo, CharacterFBodyDescription fBody, CharacterFHairDescription fHair, CharacterFHeadDescription fHead, CharacterHairColorDescription fHairColor, CharacterHairColorDescription fHairExtraColor, CharacterHairColorDescription fEyebrowsColor, CharacterSkinColorDescription fSkinColor, CharacterBagDescription fBag, CharacterMaskDescription fMask, CharacterEyeColorDescription fEyeColor, CharacterFMakeupDescription fMakeup, CharacterFMakeupEyeColorDescription fMakeupEyeColor, CharacterFMakeupLipColorDescription fMakeupLipColor, CharacterFMarkDescription fMark, CharacterKeychainDescription fKeychain, TattooDescription fTattoo) { }

	public CustomizeCharacterMessage() { }

	public CustomizationInfo CustomizationInfo() { }

	public virtual string get_Type() { }

}

