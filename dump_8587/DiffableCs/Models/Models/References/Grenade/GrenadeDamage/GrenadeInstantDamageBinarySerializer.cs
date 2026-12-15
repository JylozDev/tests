namespace Models.References.Grenade.GrenadeDamage;

[Extension]
public static class GrenadeInstantDamageBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<GrenadeDamageInterval> <>9__0_0; //Field offset: 0x8
		public static ItemReadDelegate<GrenadeDamageInterval> <>9__1_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadGrenadeInstantDamage>b__1_0(IBinaryReadStream stream1, out GrenadeDamageInterval value1) { }

		internal void <WriteGrenadeInstantDamage>b__0_0(IBinaryWriteStream stream1, GrenadeDamageInterval value1) { }

	}


	[Extension]
	public static bool TryReadGrenadeInstantDamage(IBinaryReadStream stream0, out GrenadeInstantDamage value0) { }

	[Extension]
	public static void WriteGrenadeInstantDamage(IBinaryWriteStream stream0, GrenadeInstantDamage value) { }

}

