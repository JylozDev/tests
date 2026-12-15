namespace Models.References.Debt;

[BinarySerializable]
public class DebtRewardItemDescription
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass21_0
	{
		public CharacterBodyDescription bodySkin; //Field offset: 0x0
		public CharacterFBodyDescription fBodySkin; //Field offset: 0x0

		public <>c__DisplayClass21_0`1() { }

		internal CharacterBodyDescription <New>b__0() { }

		internal CharacterFBodyDescription <New>b__1() { }

	}

	[CompilerGenerated]
	private readonly int <CryptoCoins>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Func<CharacterBodyDescription> <BodySkinFunc>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Func<CharacterFBodyDescription> <FBodySkinFunc>k__BackingField; //Field offset: 0x20

	public CharacterBodyDescription BodySkin
	{
		 get { } //Length: 37
	}

	public Func<CharacterBodyDescription> BodySkinFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int CryptoCoins
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public CharacterFBodyDescription FBodySkin
	{
		 get { } //Length: 37
	}

	public Func<CharacterFBodyDescription> FBodySkinFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsBodySkin
	{
		 get { } //Length: 49
	}

	public bool IsCryptoCoins
	{
		 get { } //Length: 8
	}

	public bool IsFBodySkin
	{
		 get { } //Length: 49
	}

	public DebtRewardItemDescription(int cryptoCoins, Func<CharacterBodyDescription> bodySkinFunc, Func<CharacterFBodyDescription> fBodySkinFunc) { }

	public CharacterBodyDescription get_BodySkin() { }

	[CompilerGenerated]
	public Func<CharacterBodyDescription> get_BodySkinFunc() { }

	[CompilerGenerated]
	public int get_CryptoCoins() { }

	public CharacterFBodyDescription get_FBodySkin() { }

	[CompilerGenerated]
	public Func<CharacterFBodyDescription> get_FBodySkinFunc() { }

	public bool get_IsBodySkin() { }

	public bool get_IsCryptoCoins() { }

	public bool get_IsFBodySkin() { }

	public IEnumItem GetSkin() { }

	public static DebtRewardItemDescription New(TItem item) { }

}

