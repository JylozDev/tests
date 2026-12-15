namespace Game.Global.SkinCenter.ViewDescriptions;

public class SkinCenterCryptoCoinsViewDescriptions : SkinCenterCellViewDescriptions<SkinCenterCryptoCoinsTierDescription, SkinCenterCryptoCoinsViewDescription>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Comparison<SkinCenterCryptoCoinsViewDescription> <>9__2_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <AfterDeserialize>b__2_0(SkinCenterCryptoCoinsViewDescription first, SkinCenterCryptoCoinsViewDescription second) { }

	}

	private readonly List<SkinCenterCryptoCoinsViewDescription> _byCryptoCoinsDesc; //Field offset: 0x28

	public SkinCenterCryptoCoinsViewDescriptions() { }

	protected virtual void AfterDeserialize() { }

	public SkinCenterCryptoCoinsViewDescription GetByCryptoCoins(int cryptoCoins) { }

}

