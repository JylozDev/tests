namespace Models.References.Realm;

[Extension]
public static class RealmConfigBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<String> <>9__0_0; //Field offset: 0x8
		public static ItemWriteDelegate<RealmRegionConfig> <>9__0_1; //Field offset: 0x10
		public static ItemReadDelegate<String> <>9__1_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadRealmConfig>b__1_0(IBinaryReadStream stream1, out string key1) { }

		internal void <WriteRealmConfig>b__0_0(IBinaryWriteStream stream1, string key1) { }

		internal void <WriteRealmConfig>b__0_1(IBinaryWriteStream stream1, RealmRegionConfig value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public ReadOnlyEnum<RealmTypeDescription> RealmTypeDescriptionEnum; //Field offset: 0x10

		public <>c__DisplayClass1_0() { }

		internal bool <TryReadRealmConfig>b__1(IBinaryReadStream stream1, out RealmRegionConfig value1) { }

	}


	[Extension]
	public static bool TryReadRealmConfig(IBinaryReadStream stream0, ReadOnlyEnum<RealmTypeDescription> RealmTypeDescriptionEnum, out RealmConfig value0) { }

	[Extension]
	public static void WriteRealmConfig(IBinaryWriteStream stream0, RealmConfig value) { }

}

