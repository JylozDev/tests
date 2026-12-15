namespace Game.Global.SkinCenter.Customization.Models;

public class CustomizationFemaleSnapshotModel : ICustomizationSnapshotModel
{
	[CompilerGenerated]
	private sealed class <GetContentToLoad>d__89 : IEnumerable<ILoadedContent>, IEnumerable, IEnumerator<ILoadedContent>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private ILoadedContent <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public CustomizationFemaleSnapshotModel <>4__this; //Field offset: 0x28
		private IEnumerator<ILoadedContent> <>7__wrap1; //Field offset: 0x30

		private override ILoadedContent System.Collections.Generic.IEnumerator<Content.ContentWrappers.ILoadedContent>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public <GetContentToLoad>d__89(int <>1__state) { }

		private void <>m__Finally1() { }

		private void <>m__Finally10() { }

		private void <>m__Finally11() { }

		private void <>m__Finally2() { }

		private void <>m__Finally3() { }

		private void <>m__Finally4() { }

		private void <>m__Finally5() { }

		private void <>m__Finally6() { }

		private void <>m__Finally7() { }

		private void <>m__Finally8() { }

		private void <>m__Finally9() { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<ILoadedContent> System.Collections.Generic.IEnumerable<Content.ContentWrappers.ILoadedContent>.GetEnumerator() { }

		[DebuggerHidden]
		private override ILoadedContent System.Collections.Generic.IEnumerator<Content.ContentWrappers.ILoadedContent>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

	}

	private readonly CustomizerViewDescription _customizerViewDescription; //Field offset: 0x10
	private int _version; //Field offset: 0x18
	private CharacterFBodyDescription _fBody; //Field offset: 0x20
	private CharacterFHairDescription _fHair; //Field offset: 0x28
	private CharacterFHeadDescription _fHead; //Field offset: 0x30
	private CharacterHairColorDescription _fHairColor; //Field offset: 0x38
	private CharacterHairColorDescription _fHairExtraColor; //Field offset: 0x40
	private CharacterHairColorDescription _fEyebrowsColor; //Field offset: 0x48
	private CharacterSkinColorDescription _fSkinColor; //Field offset: 0x50
	private CharacterBagDescription _fBag; //Field offset: 0x58
	private CharacterMaskDescription _fMask; //Field offset: 0x60
	private CharacterEyeColorDescription _fEyeColor; //Field offset: 0x68
	private CharacterFMakeupDescription _fMakeup; //Field offset: 0x70
	private CharacterFMakeupEyeColorDescription _fMakeupEyeColor; //Field offset: 0x78
	private CharacterFMakeupLipColorDescription _fMakeupLipColor; //Field offset: 0x80
	private CharacterFMarkDescription _fMark; //Field offset: 0x88
	private CharacterKeychainDescription _fKeychain; //Field offset: 0x90
	private TattooDescription _fTattoo; //Field offset: 0x98
	private bool _isCopEquipVisible; //Field offset: 0xA0
	private bool _isPrisonerEquipVisible; //Field offset: 0xA1
	private bool _isNaked; //Field offset: 0xA2
	private CopCustomizeDescription _copCustomizeDescription; //Field offset: 0xA8
	[CompilerGenerated]
	private bool <IsBagVisible>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private bool <IsBagStrapVisible>k__BackingField; //Field offset: 0xB1
	[CompilerGenerated]
	private bool <IsMaskVisible>k__BackingField; //Field offset: 0xB2
	[CompilerGenerated]
	private bool <IsDetailCustomization>k__BackingField; //Field offset: 0xB3
	[CompilerGenerated]
	private bool <IsTattooAnimationVisible>k__BackingField; //Field offset: 0xB4
	[CompilerGenerated]
	private bool <ForceBald>k__BackingField; //Field offset: 0xB5
	[CompilerGenerated]
	private int <TattooGrade>k__BackingField; //Field offset: 0xB8

	public CharacterBagViewDescription Bag
	{
		 get { } //Length: 81
	}

	public CharacterFBodyViewDescription Body
	{
		 get { } //Length: 262
	}

	public CharacterHairColorViewDescription EyebrowsColor
	{
		 get { } //Length: 81
	}

	public CharacterEyesColorViewDescription EyesColor
	{
		 get { } //Length: 81
	}

	public private bool ForceBald
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public CharacterFHairViewDescription Hair
	{
		 get { } //Length: 169
	}

	public CharacterHairColorViewDescription HairColor
	{
		 get { } //Length: 81
	}

	public CharacterHairColorViewDescription HairExtraColor
	{
		 get { } //Length: 81
	}

	public CharacterFHeadViewDescription Head
	{
		 get { } //Length: 84
	}

	public private bool IsBagStrapVisible
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private bool IsBagVisible
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private bool IsDetailCustomization
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private bool IsMaskVisible
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private bool IsTattooAnimationVisible
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public CharacterKeychainViewDescription Keychain
	{
		 get { } //Length: 84
	}

	public CharacterKeychainsViewDescription KeychainsViewDescription
	{
		 get { } //Length: 27
	}

	public CharacterFMakeupViewDescription Makeup
	{
		 get { } //Length: 84
	}

	public CharacterFMakeupEyesColorViewDescription MakeupEyesColor
	{
		 get { } //Length: 84
	}

	public CharacterFMakeupLipColorsViewDescription MakeupLipsColor
	{
		 get { } //Length: 87
	}

	public CharacterFMarkViewDescription Mark
	{
		 get { } //Length: 87
	}

	public CharacterFMaskViewDescription Mask
	{
		 get { } //Length: 148
	}

	public MaskType MaskType
	{
		 get { } //Length: 45
	}

	public CharacterSkinColorViewDescription SkinColor
	{
		 get { } //Length: 142
	}

	public CharacterTattooSetViewDescription Tattoo
	{
		 get { } //Length: 87
	}

	public private int TattooGrade
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public CustomizationFemaleSnapshotModel(CustomizerViewDescription customizerViewDescription) { }

	public CharacterBagViewDescription get_Bag() { }

	public CharacterFBodyViewDescription get_Body() { }

	public CharacterHairColorViewDescription get_EyebrowsColor() { }

	public CharacterEyesColorViewDescription get_EyesColor() { }

	[CompilerGenerated]
	public bool get_ForceBald() { }

	public CharacterFHairViewDescription get_Hair() { }

	public CharacterHairColorViewDescription get_HairColor() { }

	public CharacterHairColorViewDescription get_HairExtraColor() { }

	public CharacterFHeadViewDescription get_Head() { }

	[CompilerGenerated]
	public bool get_IsBagStrapVisible() { }

	[CompilerGenerated]
	public bool get_IsBagVisible() { }

	[CompilerGenerated]
	public bool get_IsDetailCustomization() { }

	[CompilerGenerated]
	public bool get_IsMaskVisible() { }

	[CompilerGenerated]
	public bool get_IsTattooAnimationVisible() { }

	public CharacterKeychainViewDescription get_Keychain() { }

	public CharacterKeychainsViewDescription get_KeychainsViewDescription() { }

	public CharacterFMakeupViewDescription get_Makeup() { }

	public CharacterFMakeupEyesColorViewDescription get_MakeupEyesColor() { }

	public CharacterFMakeupLipColorsViewDescription get_MakeupLipsColor() { }

	public CharacterFMarkViewDescription get_Mark() { }

	public CharacterFMaskViewDescription get_Mask() { }

	public MaskType get_MaskType() { }

	public CharacterSkinColorViewDescription get_SkinColor() { }

	public CharacterTattooSetViewDescription get_Tattoo() { }

	[CompilerGenerated]
	public int get_TattooGrade() { }

	[IteratorStateMachine(typeof(<GetContentToLoad>d__89))]
	public override IEnumerable<ILoadedContent> GetContentToLoad() { }

	public override bool IsEquals(int version, CharacterCustomizationModel characterCustomizationModel) { }

	public override void Set(ICustomizationModel customizationModel, int version, CharacterCustomizationModel characterCustomizationModel) { }

	[CompilerGenerated]
	private void set_ForceBald(bool value) { }

	[CompilerGenerated]
	private void set_IsBagStrapVisible(bool value) { }

	[CompilerGenerated]
	private void set_IsBagVisible(bool value) { }

	[CompilerGenerated]
	private void set_IsDetailCustomization(bool value) { }

	[CompilerGenerated]
	private void set_IsMaskVisible(bool value) { }

	[CompilerGenerated]
	private void set_IsTattooAnimationVisible(bool value) { }

	[CompilerGenerated]
	private void set_TattooGrade(int value) { }

}

