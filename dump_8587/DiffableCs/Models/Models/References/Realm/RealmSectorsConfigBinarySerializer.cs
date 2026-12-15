namespace Models.References.Realm;

[Extension]
public static class RealmSectorsConfigBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<SectorDescription> <>9__0_0; //Field offset: 0x8
		public static ItemWriteDelegate<SectorDescription> <>9__0_2; //Field offset: 0x10
		public static ItemWriteDelegate<HashSet`1<SectorDescription>> <>9__0_1; //Field offset: 0x18
		public static Func<Func`1<SectorDescription>, SectorDescription> <>9__2_4; //Field offset: 0x20
		public static Func<Func`1<SectorDescription>, SectorDescription> <>9__2_6; //Field offset: 0x28
		public static Func<HashSet`1<Func`1<SectorDescription>>, HashSet`1<SectorDescription>> <>9__2_5; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal SectorDescription <TryReadLazy>b__2_4(Func<SectorDescription> key1) { }

		internal HashSet<SectorDescription> <TryReadLazy>b__2_5(HashSet<Func`1<SectorDescription>> value1) { }

		internal SectorDescription <TryReadLazy>b__2_6(Func<SectorDescription> value2) { }

		internal void <WriteRealmSectorsConfig>b__0_0(IBinaryWriteStream stream1, SectorDescription key1) { }

		internal void <WriteRealmSectorsConfig>b__0_1(IBinaryWriteStream stream1, HashSet<SectorDescription> value1) { }

		internal void <WriteRealmSectorsConfig>b__0_2(IBinaryWriteStream stream2, SectorDescription value2) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public ReadOnlyEnum<SectorDescription> SectorDescriptionEnum; //Field offset: 0x10
		public IReadOnlyDictionary<Func`1<SectorDescription>, HashSet`1<Func`1<SectorDescription>>> temp; //Field offset: 0x18
		public ItemReadDelegate<Func`1<SectorDescription>> <>9__3; //Field offset: 0x20

		public <>c__DisplayClass2_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<SectorDescription>& key1) { }

		internal bool <TryReadLazy>b__1(IBinaryReadStream stream1, out HashSet<Func`1<SectorDescription>>& value1) { }

		internal IReadOnlyDictionary<SectorDescription, HashSet`1<SectorDescription>> <TryReadLazy>b__2() { }

		internal bool <TryReadLazy>b__3(IBinaryReadStream stream2, out Func<SectorDescription>& value2) { }

	}


	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<SectorDescription> SectorDescriptionEnum, out Lazy<IReadOnlyDictionary`2<SectorDescription, HashSet`1<SectorDescription>>>& value0) { }

	[Extension]
	public static bool TryReadRealmSectorsConfig(IBinaryReadStream stream0, ReadOnlyEnum<SectorDescription> SectorDescriptionEnum, out RealmSectorsConfig value0) { }

	[Extension]
	public static void WriteRealmSectorsConfig(IBinaryWriteStream stream0, RealmSectorsConfig value) { }

}

