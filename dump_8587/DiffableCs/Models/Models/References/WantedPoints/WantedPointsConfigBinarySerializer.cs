namespace Models.References.WantedPoints;

[Extension]
public static class WantedPointsConfigBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<PlayerRoleDescription> <>9__0_0; //Field offset: 0x8
		public static ItemWriteDelegate<Int32> <>9__0_1; //Field offset: 0x10
		public static ItemReadDelegate<Int32> <>9__2_1; //Field offset: 0x18
		public static Func<Func`1<PlayerRoleDescription>, PlayerRoleDescription> <>9__2_3; //Field offset: 0x20
		public static Func<Int32, Int32> <>9__2_4; //Field offset: 0x28

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadLazy>b__2_1(IBinaryReadStream stream1, out int value1) { }

		internal PlayerRoleDescription <TryReadLazy>b__2_3(Func<PlayerRoleDescription> key1) { }

		internal int <TryReadLazy>b__2_4(int value1) { }

		internal void <WriteWantedPointsConfig>b__0_0(IBinaryWriteStream stream1, PlayerRoleDescription key1) { }

		internal void <WriteWantedPointsConfig>b__0_1(IBinaryWriteStream stream1, int value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public ReadOnlyEnum<PlayerRoleDescription> PlayerRoleDescriptionEnum; //Field offset: 0x10
		public IReadOnlyDictionary<Func`1<PlayerRoleDescription>, Int32> temp; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<PlayerRoleDescription>& key1) { }

		internal IReadOnlyDictionary<PlayerRoleDescription, Int32> <TryReadLazy>b__2() { }

	}


	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<PlayerRoleDescription> PlayerRoleDescriptionEnum, out Lazy<IReadOnlyDictionary`2<PlayerRoleDescription, Int32>>& value0) { }

	[Extension]
	public static bool TryReadWantedPointsConfig(IBinaryReadStream stream0, ReadOnlyEnum<PlayerRoleDescription> PlayerRoleDescriptionEnum, out WantedPointsConfig value0) { }

	[Extension]
	public static void WriteWantedPointsConfig(IBinaryWriteStream stream0, WantedPointsConfig value) { }

}

