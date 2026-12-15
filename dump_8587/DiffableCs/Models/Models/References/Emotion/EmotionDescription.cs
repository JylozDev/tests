namespace Models.References.Emotion;

[BinarySerializable]
public class EmotionDescription : MyEnumItem
{
	[CompilerGenerated]
	private readonly bool <IsAvailable>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <CryptoCoinsPrice>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly int <CompensationCryptoCoins>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly int <ImprisonmentYearsRequired>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private readonly bool <IsHidden>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Func<EmotionBlendTreeDescription> <MalePreCastAnimationFunc>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly Func<EmotionBlendTreeDescription> <MaleCastAnimationFunc>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly Func<EmotionBlendTreeDescription> <FemalePreCastAnimationFunc>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly Func<EmotionBlendTreeDescription> <FemaleCastAnimationFunc>k__BackingField; //Field offset: 0x50

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"cryptoCoinsPrice", "imprisonmentYearsRequired"})]
	public ValueTuple<Int32, Int32> BuyParams
	{
		 get { } //Length: 81
	}

	public int CompensationCryptoCoins
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int CryptoCoinsPrice
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public EmotionBlendTreeDescription FemaleCastAnimation
	{
		 get { } //Length: 37
	}

	public Func<EmotionBlendTreeDescription> FemaleCastAnimationFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public EmotionBlendTreeDescription FemalePreCastAnimation
	{
		 get { } //Length: 37
	}

	public Func<EmotionBlendTreeDescription> FemalePreCastAnimationFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool HasPrice
	{
		 get { } //Length: 8
	}

	public int ImprisonmentYearsRequired
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public bool IsAvailable
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsHidden
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public EmotionBlendTreeDescription MaleCastAnimation
	{
		 get { } //Length: 37
	}

	public Func<EmotionBlendTreeDescription> MaleCastAnimationFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public EmotionBlendTreeDescription MalePreCastAnimation
	{
		 get { } //Length: 37
	}

	public Func<EmotionBlendTreeDescription> MalePreCastAnimationFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public EmotionDescription(string id, int index, bool isAvailable, int cryptoCoinsPrice, int imprisonmentYearsRequired, bool isHidden, Func<EmotionBlendTreeDescription> malePreCastAnimationFunc, Func<EmotionBlendTreeDescription> maleCastAnimationFunc, Func<EmotionBlendTreeDescription> femalePreCastAnimationFunc, Func<EmotionBlendTreeDescription> femaleCastAnimationFunc, int compensationCryptoCoins = 0) { }

	public ValueTuple<Int32, Int32> get_BuyParams() { }

	[CompilerGenerated]
	public int get_CompensationCryptoCoins() { }

	[CompilerGenerated]
	public int get_CryptoCoinsPrice() { }

	public EmotionBlendTreeDescription get_FemaleCastAnimation() { }

	[CompilerGenerated]
	public Func<EmotionBlendTreeDescription> get_FemaleCastAnimationFunc() { }

	public EmotionBlendTreeDescription get_FemalePreCastAnimation() { }

	[CompilerGenerated]
	public Func<EmotionBlendTreeDescription> get_FemalePreCastAnimationFunc() { }

	public bool get_HasPrice() { }

	[CompilerGenerated]
	public int get_ImprisonmentYearsRequired() { }

	[CompilerGenerated]
	public bool get_IsAvailable() { }

	[CompilerGenerated]
	public bool get_IsHidden() { }

	public EmotionBlendTreeDescription get_MaleCastAnimation() { }

	[CompilerGenerated]
	public Func<EmotionBlendTreeDescription> get_MaleCastAnimationFunc() { }

	public EmotionBlendTreeDescription get_MalePreCastAnimation() { }

	[CompilerGenerated]
	public Func<EmotionBlendTreeDescription> get_MalePreCastAnimationFunc() { }

}

