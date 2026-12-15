namespace Models.References.Transaction;

[Extension]
public static class TransactionTierDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<SteamCurrencyDescription> <>9__0_0; //Field offset: 0x8
		public static ItemWriteDelegate<Int32> <>9__0_1; //Field offset: 0x10
		public static ItemWriteDelegate<SteamLanguageDescription> <>9__0_2; //Field offset: 0x18
		public static ItemWriteDelegate<String> <>9__0_3; //Field offset: 0x20
		public static ItemReadDelegate<Int32> <>9__2_1; //Field offset: 0x28
		public static Func<Func`1<SteamCurrencyDescription>, SteamCurrencyDescription> <>9__2_3; //Field offset: 0x30
		public static Func<Int32, Int32> <>9__2_4; //Field offset: 0x38
		public static ItemReadDelegate<String> <>9__3_1; //Field offset: 0x40
		public static Func<Func`1<SteamLanguageDescription>, SteamLanguageDescription> <>9__3_3; //Field offset: 0x48
		public static Func<String, String> <>9__3_4; //Field offset: 0x50

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadLazy>b__2_1(IBinaryReadStream stream1, out int value1) { }

		internal SteamCurrencyDescription <TryReadLazy>b__2_3(Func<SteamCurrencyDescription> key1) { }

		internal int <TryReadLazy>b__2_4(int value1) { }

		internal bool <TryReadLazy>b__3_1(IBinaryReadStream stream1, out string value1) { }

		internal SteamLanguageDescription <TryReadLazy>b__3_3(Func<SteamLanguageDescription> key1) { }

		internal string <TryReadLazy>b__3_4(string value1) { }

		internal void <WriteTransactionTierDescription>b__0_0(IBinaryWriteStream stream1, SteamCurrencyDescription key1) { }

		internal void <WriteTransactionTierDescription>b__0_1(IBinaryWriteStream stream1, int value1) { }

		internal void <WriteTransactionTierDescription>b__0_2(IBinaryWriteStream stream1, SteamLanguageDescription key1) { }

		internal void <WriteTransactionTierDescription>b__0_3(IBinaryWriteStream stream1, string value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public ReadOnlyEnum<SteamCurrencyDescription> SteamCurrencyDescriptionEnum; //Field offset: 0x10
		public IReadOnlyDictionary<Func`1<SteamCurrencyDescription>, Int32> temp; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<SteamCurrencyDescription>& key1) { }

		internal IReadOnlyDictionary<SteamCurrencyDescription, Int32> <TryReadLazy>b__2() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public ReadOnlyEnum<SteamLanguageDescription> SteamLanguageDescriptionEnum; //Field offset: 0x10
		public IReadOnlyDictionary<Func`1<SteamLanguageDescription>, String> temp; //Field offset: 0x18

		public <>c__DisplayClass3_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<SteamLanguageDescription>& key1) { }

		internal IReadOnlyDictionary<SteamLanguageDescription, String> <TryReadLazy>b__2() { }

	}


	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<SteamCurrencyDescription> SteamCurrencyDescriptionEnum, out Lazy<IReadOnlyDictionary`2<SteamCurrencyDescription, Int32>>& value0) { }

	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<SteamLanguageDescription> SteamLanguageDescriptionEnum, out Lazy<IReadOnlyDictionary`2<SteamLanguageDescription, String>>& value0) { }

	[Extension]
	public static bool TryReadTransactionTierDescription(IBinaryReadStream stream0, ReadOnlyEnum<SteamCurrencyDescription> SteamCurrencyDescriptionEnum, ReadOnlyEnum<SteamLanguageDescription> SteamLanguageDescriptionEnum, out TransactionTierDescription value0) { }

	[Extension]
	public static void WriteTransactionTierDescription(IBinaryWriteStream stream0, TransactionTierDescription value) { }

}

