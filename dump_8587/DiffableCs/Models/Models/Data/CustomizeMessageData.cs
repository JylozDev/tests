namespace Models.Data;

public class CustomizeMessageData : CompositeData
{
	private readonly IPrimitiveData<CharacterSexDescription> _sex; //Field offset: 0x20
	private readonly IPrimitiveData<CharacterBeardDescription> _beard; //Field offset: 0x28
	private readonly IPrimitiveData<CharacterBodyDescription> _body; //Field offset: 0x30
	private readonly IPrimitiveData<CharacterHairDescription> _hair; //Field offset: 0x38
	private readonly IPrimitiveData<CharacterHeadDescription> _head; //Field offset: 0x40
	private readonly IPrimitiveData<CharacterHairColorDescription> _hairColor; //Field offset: 0x48
	private readonly IPrimitiveData<CharacterHairColorDescription> _hairExtraColor; //Field offset: 0x50
	private readonly IPrimitiveData<CharacterHairColorDescription> _eyebrowsColor; //Field offset: 0x58
	private readonly IPrimitiveData<CharacterHairColorDescription> _beardColor; //Field offset: 0x60
	private readonly IPrimitiveData<CharacterHairColorDescription> _beardExtraColor; //Field offset: 0x68
	private readonly IPrimitiveData<CharacterSkinColorDescription> _skinColor; //Field offset: 0x70
	private readonly IPrimitiveData<CharacterBagDescription> _bag; //Field offset: 0x78
	private readonly IPrimitiveData<CharacterMaskDescription> _mask; //Field offset: 0x80
	private readonly IPrimitiveData<CharacterEyeColorDescription> _eyeColor; //Field offset: 0x88
	private readonly IPrimitiveData<CharacterMarkDescription> _mark; //Field offset: 0x90
	private readonly IPrimitiveData<CharacterKeychainDescription> _keychain; //Field offset: 0x98
	private readonly IPrimitiveData<TattooDescription> _tattoo; //Field offset: 0xA0
	private readonly IPrimitiveData<CharacterFBodyDescription> _fBody; //Field offset: 0xA8
	private readonly IPrimitiveData<CharacterFHairDescription> _fHair; //Field offset: 0xB0
	private readonly IPrimitiveData<CharacterFHeadDescription> _fHead; //Field offset: 0xB8
	private readonly IPrimitiveData<CharacterHairColorDescription> _fHairColor; //Field offset: 0xC0
	private readonly IPrimitiveData<CharacterHairColorDescription> _fHairExtraColor; //Field offset: 0xC8
	private readonly IPrimitiveData<CharacterHairColorDescription> _fEyebrowsColor; //Field offset: 0xD0
	private readonly IPrimitiveData<CharacterSkinColorDescription> _fSkinColor; //Field offset: 0xD8
	private readonly IPrimitiveData<CharacterBagDescription> _fBag; //Field offset: 0xE0
	private readonly IPrimitiveData<CharacterMaskDescription> _fMask; //Field offset: 0xE8
	private readonly IPrimitiveData<CharacterEyeColorDescription> _fEyeColor; //Field offset: 0xF0
	private readonly IPrimitiveData<CharacterFMakeupDescription> _fMakeup; //Field offset: 0xF8
	private readonly IPrimitiveData<CharacterFMakeupEyeColorDescription> _fMakeupEyeColor; //Field offset: 0x100
	private readonly IPrimitiveData<CharacterFMakeupLipColorDescription> _fMakeupLipColor; //Field offset: 0x108
	private readonly IPrimitiveData<CharacterFMarkDescription> _fMark; //Field offset: 0x110
	private readonly IPrimitiveData<CharacterKeychainDescription> _fKeychain; //Field offset: 0x118
	private readonly IPrimitiveData<TattooDescription> _fTattoo; //Field offset: 0x120

	public CustomizeMessageData() { }

	public CustomizationInfo GetCustomizationInfo() { }

	public void Set(CharacterSexDescription sex, CharacterBeardDescription beard, CharacterBodyDescription body, CharacterHairDescription hair, CharacterHeadDescription head, CharacterHairColorDescription hairColor, CharacterHairColorDescription hairExtraColor, CharacterHairColorDescription eyebrowsColor, CharacterHairColorDescription beardColor, CharacterHairColorDescription beardExtraColor, CharacterSkinColorDescription skinColor, CharacterBagDescription bag, CharacterMaskDescription mask, CharacterEyeColorDescription eyeColor, CharacterMarkDescription mark, CharacterKeychainDescription keychain, TattooDescription tattoo, CharacterFBodyDescription fBody, CharacterFHairDescription fHair, CharacterFHeadDescription fHead, CharacterHairColorDescription fHairColor, CharacterHairColorDescription fHairExtraColor, CharacterHairColorDescription fEyebrowsColor, CharacterSkinColorDescription fSkinColor, CharacterBagDescription fBag, CharacterMaskDescription fMask, CharacterEyeColorDescription fEyeColor, CharacterFMakeupDescription fMakeup, CharacterFMakeupEyeColorDescription fMakeupEyeColor, CharacterFMakeupLipColorDescription fMakeupLipColor, CharacterFMarkDescription fMark, CharacterKeychainDescription fKeychain, TattooDescription fTattoo) { }

}

