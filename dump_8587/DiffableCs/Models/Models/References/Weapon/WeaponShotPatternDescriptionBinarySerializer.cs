namespace Models.References.Weapon;

[Extension]
public static class WeaponShotPatternDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<WeaponShotPattern> <>9__0_0; //Field offset: 0x8
		public static ItemReadDelegate<WeaponShotPattern> <>9__1_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadWeaponShotPatternDescription>b__1_0(IBinaryReadStream stream1, out WeaponShotPattern value1) { }

		internal void <WriteWeaponShotPatternDescription>b__0_0(IBinaryWriteStream stream1, WeaponShotPattern value1) { }

	}


	[Extension]
	public static bool TryReadWeaponShotPatternDescription(IBinaryReadStream stream0, out WeaponShotPatternDescription value0) { }

	[Extension]
	public static void WriteWeaponShotPatternDescription(IBinaryWriteStream stream0, WeaponShotPatternDescription value) { }

}

