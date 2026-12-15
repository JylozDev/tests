namespace Models.References.SettlementDatabaseEntity;

[Extension]
public static class SettlementDatabaseEntitiesDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<String> <>9__0_0; //Field offset: 0x8
		public static ItemWriteDelegate<KinematicObjectsControllerEntityDescription> <>9__0_1; //Field offset: 0x10
		public static ItemWriteDelegate<String> <>9__0_2; //Field offset: 0x18
		public static ItemWriteDelegate<LocationDefenseBlockDescription> <>9__0_3; //Field offset: 0x20
		public static ItemReadDelegate<String> <>9__2_0; //Field offset: 0x28
		public static Func<String, String> <>9__2_3; //Field offset: 0x30
		public static Func<Func`1<KinematicObjectsControllerEntityDescription>, KinematicObjectsControllerEntityDescription> <>9__2_4; //Field offset: 0x38
		public static ItemReadDelegate<String> <>9__3_0; //Field offset: 0x40
		public static Func<String, String> <>9__3_3; //Field offset: 0x48
		public static Func<Func`1<LocationDefenseBlockDescription>, LocationDefenseBlockDescription> <>9__3_4; //Field offset: 0x50

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadLazy>b__2_0(IBinaryReadStream stream1, out string key1) { }

		internal string <TryReadLazy>b__2_3(string key1) { }

		internal KinematicObjectsControllerEntityDescription <TryReadLazy>b__2_4(Func<KinematicObjectsControllerEntityDescription> value1) { }

		internal bool <TryReadLazy>b__3_0(IBinaryReadStream stream1, out string key1) { }

		internal string <TryReadLazy>b__3_3(string key1) { }

		internal LocationDefenseBlockDescription <TryReadLazy>b__3_4(Func<LocationDefenseBlockDescription> value1) { }

		internal void <WriteSettlementDatabaseEntitiesDescription>b__0_0(IBinaryWriteStream stream1, string key1) { }

		internal void <WriteSettlementDatabaseEntitiesDescription>b__0_1(IBinaryWriteStream stream1, KinematicObjectsControllerEntityDescription value1) { }

		internal void <WriteSettlementDatabaseEntitiesDescription>b__0_2(IBinaryWriteStream stream1, string key1) { }

		internal void <WriteSettlementDatabaseEntitiesDescription>b__0_3(IBinaryWriteStream stream1, LocationDefenseBlockDescription value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public ReadOnlyEnum<KinematicObjectsControllerEntityDescription> KinematicObjectsControllerEntityDescriptionEnum; //Field offset: 0x10
		public IReadOnlyDictionary<String, Func`1<KinematicObjectsControllerEntityDescription>> temp; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal bool <TryReadLazy>b__1(IBinaryReadStream stream1, out Func<KinematicObjectsControllerEntityDescription>& value1) { }

		internal IReadOnlyDictionary<String, KinematicObjectsControllerEntityDescription> <TryReadLazy>b__2() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public ReadOnlyEnum<LocationDefenseBlockDescription> LocationDefenseBlockDescriptionEnum; //Field offset: 0x10
		public IReadOnlyDictionary<String, Func`1<LocationDefenseBlockDescription>> temp; //Field offset: 0x18

		public <>c__DisplayClass3_0() { }

		internal bool <TryReadLazy>b__1(IBinaryReadStream stream1, out Func<LocationDefenseBlockDescription>& value1) { }

		internal IReadOnlyDictionary<String, LocationDefenseBlockDescription> <TryReadLazy>b__2() { }

	}


	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<KinematicObjectsControllerEntityDescription> KinematicObjectsControllerEntityDescriptionEnum, out Lazy<IReadOnlyDictionary`2<String, KinematicObjectsControllerEntityDescription>>& value0) { }

	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<LocationDefenseBlockDescription> LocationDefenseBlockDescriptionEnum, out Lazy<IReadOnlyDictionary`2<String, LocationDefenseBlockDescription>>& value0) { }

	[Extension]
	public static bool TryReadSettlementDatabaseEntitiesDescription(IBinaryReadStream stream0, ReadOnlyEnum<KinematicObjectsControllerEntityDescription> KinematicObjectsControllerEntityDescriptionEnum, ReadOnlyEnum<LocationDefenseBlockDescription> LocationDefenseBlockDescriptionEnum, out SettlementDatabaseEntitiesDescription value0) { }

	[Extension]
	public static void WriteSettlementDatabaseEntitiesDescription(IBinaryWriteStream stream0, SettlementDatabaseEntitiesDescription value) { }

}

