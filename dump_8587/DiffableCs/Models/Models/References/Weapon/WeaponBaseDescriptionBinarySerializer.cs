namespace Models.References.Weapon;

[Extension]
public static class WeaponBaseDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<WeaponDescription> <>9__0_0; //Field offset: 0x8
		public static Func<Func`1<WeaponDescription>, WeaponDescription> <>9__2_2; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal WeaponDescription <TryReadLazy>b__2_2(Func<WeaponDescription> value1) { }

		internal void <WriteWeaponBaseDescription>b__0_0(IBinaryWriteStream stream1, WeaponDescription value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public ReadOnlyEnum<WeaponDescription> WeaponDescriptionEnum; //Field offset: 0x10
		public IReadOnlyList<Func`1<WeaponDescription>> temp; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<WeaponDescription>& value1) { }

		internal IReadOnlyList<WeaponDescription> <TryReadLazy>b__1() { }

	}


	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<WeaponDescription> WeaponDescriptionEnum, out Lazy<IReadOnlyList`1<WeaponDescription>>& value0) { }

	[Extension]
	public static bool TryReadWeaponBaseDescription(IBinaryReadStream stream0, ReadOnlyEnum<WeaponDescription> WeaponDescriptionEnum, out WeaponBaseDescription value0) { }

	[Extension]
	public static void WriteWeaponBaseDescription(IBinaryWriteStream stream0, WeaponBaseDescription value) { }

}

