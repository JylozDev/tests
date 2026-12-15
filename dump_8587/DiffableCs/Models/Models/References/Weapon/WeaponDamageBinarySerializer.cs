namespace Models.References.Weapon;

[Extension]
public static class WeaponDamageBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<WeaponDamageInterval> <>9__0_0; //Field offset: 0x8
		public static ItemReadDelegate<WeaponDamageInterval> <>9__1_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadWeaponDamage>b__1_0(IBinaryReadStream stream1, out WeaponDamageInterval value1) { }

		internal void <WriteWeaponDamage>b__0_0(IBinaryWriteStream stream1, WeaponDamageInterval value1) { }

	}


	[Extension]
	public static bool TryReadWeaponDamage(IBinaryReadStream stream0, out WeaponDamage value0) { }

	[Extension]
	public static void WriteWeaponDamage(IBinaryWriteStream stream0, WeaponDamage value) { }

}

