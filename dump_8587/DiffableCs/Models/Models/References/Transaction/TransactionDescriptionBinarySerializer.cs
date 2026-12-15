namespace Models.References.Transaction;

[Extension]
public static class TransactionDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<SteamLanguageDescription> <>9__0_0; //Field offset: 0x8
		public static ItemWriteDelegate<String> <>9__0_1; //Field offset: 0x10
		public static ItemReadDelegate<String> <>9__2_1; //Field offset: 0x18
		public static Func<Func`1<SteamLanguageDescription>, SteamLanguageDescription> <>9__2_3; //Field offset: 0x20
		public static Func<String, String> <>9__2_4; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadLazy>b__2_1(IBinaryReadStream stream1, out string value1) { }

		internal SteamLanguageDescription <TryReadLazy>b__2_3(Func<SteamLanguageDescription> key1) { }

		internal string <TryReadLazy>b__2_4(string value1) { }

		internal void <WriteTransactionDescription>b__0_0(IBinaryWriteStream stream1, SteamLanguageDescription key1) { }

		internal void <WriteTransactionDescription>b__0_1(IBinaryWriteStream stream1, string value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public ReadOnlyEnum<SteamLanguageDescription> SteamLanguageDescriptionEnum; //Field offset: 0x10
		public IReadOnlyDictionary<Func`1<SteamLanguageDescription>, String> temp; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<SteamLanguageDescription>& key1) { }

		internal IReadOnlyDictionary<SteamLanguageDescription, String> <TryReadLazy>b__2() { }

	}


	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<SteamLanguageDescription> SteamLanguageDescriptionEnum, out Lazy<IReadOnlyDictionary`2<SteamLanguageDescription, String>>& value0) { }

	[Extension]
	public static bool TryReadTransactionDescription(IBinaryReadStream stream0, ReadOnlyEnum<CryptoCoinsPackDescription> CryptoCoinsPackDescriptionEnum, ReadOnlyEnum<ShopPackDescription> ShopPackDescriptionEnum, ReadOnlyEnum<SteamLanguageDescription> SteamLanguageDescriptionEnum, ReadOnlyEnum<TransactionTierDescription> TransactionTierDescriptionEnum, out TransactionDescription value0) { }

	[Extension]
	public static void WriteTransactionDescription(IBinaryWriteStream stream0, TransactionDescription value) { }

}

