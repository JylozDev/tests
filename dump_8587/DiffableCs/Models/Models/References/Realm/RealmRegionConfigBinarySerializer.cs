namespace Models.References.Realm;

[Extension]
public static class RealmRegionConfigBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<RealmTypeDescription> <>9__0_0; //Field offset: 0x8
		public static ItemWriteDelegate<RealmScheduleConfig> <>9__0_1; //Field offset: 0x10
		public static ItemReadDelegate<RealmScheduleConfig> <>9__2_1; //Field offset: 0x18
		public static Func<Func`1<RealmTypeDescription>, RealmTypeDescription> <>9__2_3; //Field offset: 0x20
		public static Func<RealmScheduleConfig, RealmScheduleConfig> <>9__2_4; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadLazy>b__2_1(IBinaryReadStream stream1, out RealmScheduleConfig value1) { }

		internal RealmTypeDescription <TryReadLazy>b__2_3(Func<RealmTypeDescription> key1) { }

		internal RealmScheduleConfig <TryReadLazy>b__2_4(RealmScheduleConfig value1) { }

		internal void <WriteRealmRegionConfig>b__0_0(IBinaryWriteStream stream1, RealmTypeDescription key1) { }

		internal void <WriteRealmRegionConfig>b__0_1(IBinaryWriteStream stream1, RealmScheduleConfig value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public ReadOnlyEnum<RealmTypeDescription> RealmTypeDescriptionEnum; //Field offset: 0x10
		public IReadOnlyDictionary<Func`1<RealmTypeDescription>, RealmScheduleConfig> temp; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<RealmTypeDescription>& key1) { }

		internal IReadOnlyDictionary<RealmTypeDescription, RealmScheduleConfig> <TryReadLazy>b__2() { }

	}


	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<RealmTypeDescription> RealmTypeDescriptionEnum, out Lazy<IReadOnlyDictionary`2<RealmTypeDescription, RealmScheduleConfig>>& value0) { }

	[Extension]
	public static bool TryReadRealmRegionConfig(IBinaryReadStream stream0, ReadOnlyEnum<RealmTypeDescription> RealmTypeDescriptionEnum, out RealmRegionConfig value0) { }

	[Extension]
	public static void WriteRealmRegionConfig(IBinaryWriteStream stream0, RealmRegionConfig value) { }

}

