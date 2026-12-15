namespace Models.References.Battle;

[Extension]
public static class PlayerRolesConfigBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<PlayerRoleDescription> <>9__0_0; //Field offset: 0x8
		public static ItemWriteDelegate<PlayerRoleDescription> <>9__0_4; //Field offset: 0x10
		public static ItemWriteDelegate<HashSet`1<PlayerRoleDescription>> <>9__0_1; //Field offset: 0x18
		public static ItemWriteDelegate<PlayerRoleDescription> <>9__0_2; //Field offset: 0x20
		public static ItemWriteDelegate<PlayerRoleDescription> <>9__0_3; //Field offset: 0x28
		public static Func<Func`1<PlayerRoleDescription>, PlayerRoleDescription> <>9__2_4; //Field offset: 0x30
		public static Func<Func`1<PlayerRoleDescription>, PlayerRoleDescription> <>9__2_6; //Field offset: 0x38
		public static Func<HashSet`1<Func`1<PlayerRoleDescription>>, HashSet`1<PlayerRoleDescription>> <>9__2_5; //Field offset: 0x40
		public static Func<Func`1<PlayerRoleDescription>, PlayerRoleDescription> <>9__3_3; //Field offset: 0x48
		public static Func<Func`1<PlayerRoleDescription>, PlayerRoleDescription> <>9__3_4; //Field offset: 0x50

		private static <>c() { }

		public <>c() { }

		internal PlayerRoleDescription <TryReadLazy>b__2_4(Func<PlayerRoleDescription> key1) { }

		internal HashSet<PlayerRoleDescription> <TryReadLazy>b__2_5(HashSet<Func`1<PlayerRoleDescription>> value1) { }

		internal PlayerRoleDescription <TryReadLazy>b__2_6(Func<PlayerRoleDescription> value2) { }

		internal PlayerRoleDescription <TryReadLazy>b__3_3(Func<PlayerRoleDescription> key1) { }

		internal PlayerRoleDescription <TryReadLazy>b__3_4(Func<PlayerRoleDescription> value1) { }

		internal void <WritePlayerRolesConfig>b__0_0(IBinaryWriteStream stream1, PlayerRoleDescription key1) { }

		internal void <WritePlayerRolesConfig>b__0_1(IBinaryWriteStream stream1, HashSet<PlayerRoleDescription> value1) { }

		internal void <WritePlayerRolesConfig>b__0_2(IBinaryWriteStream stream1, PlayerRoleDescription key1) { }

		internal void <WritePlayerRolesConfig>b__0_3(IBinaryWriteStream stream1, PlayerRoleDescription value1) { }

		internal void <WritePlayerRolesConfig>b__0_4(IBinaryWriteStream stream2, PlayerRoleDescription value2) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public ReadOnlyEnum<PlayerRoleDescription> PlayerRoleDescriptionEnum; //Field offset: 0x10
		public IReadOnlyDictionary<Func`1<PlayerRoleDescription>, HashSet`1<Func`1<PlayerRoleDescription>>> temp; //Field offset: 0x18
		public ItemReadDelegate<Func`1<PlayerRoleDescription>> <>9__3; //Field offset: 0x20

		public <>c__DisplayClass2_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<PlayerRoleDescription>& key1) { }

		internal bool <TryReadLazy>b__1(IBinaryReadStream stream1, out HashSet<Func`1<PlayerRoleDescription>>& value1) { }

		internal IReadOnlyDictionary<PlayerRoleDescription, HashSet`1<PlayerRoleDescription>> <TryReadLazy>b__2() { }

		internal bool <TryReadLazy>b__3(IBinaryReadStream stream2, out Func<PlayerRoleDescription>& value2) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public ReadOnlyEnum<PlayerRoleDescription> PlayerRoleDescriptionEnum; //Field offset: 0x10
		public IReadOnlyDictionary<Func`1<PlayerRoleDescription>, Func`1<PlayerRoleDescription>> temp; //Field offset: 0x18

		public <>c__DisplayClass3_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<PlayerRoleDescription>& key1) { }

		internal bool <TryReadLazy>b__1(IBinaryReadStream stream1, out Func<PlayerRoleDescription>& value1) { }

		internal IReadOnlyDictionary<PlayerRoleDescription, PlayerRoleDescription> <TryReadLazy>b__2() { }

	}


	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<PlayerRoleDescription> PlayerRoleDescriptionEnum, out Lazy<IReadOnlyDictionary`2<PlayerRoleDescription, HashSet`1<PlayerRoleDescription>>>& value0) { }

	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<PlayerRoleDescription> PlayerRoleDescriptionEnum, out Lazy<IReadOnlyDictionary`2<PlayerRoleDescription, PlayerRoleDescription>>& value0) { }

	[Extension]
	public static bool TryReadPlayerRolesConfig(IBinaryReadStream stream0, ReadOnlyEnum<PlayerRoleDescription> PlayerRoleDescriptionEnum, out PlayerRolesConfig value0) { }

	[Extension]
	public static void WritePlayerRolesConfig(IBinaryWriteStream stream0, PlayerRolesConfig value) { }

}

