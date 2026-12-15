namespace Models.References.Realm;

[Extension]
public static class RealmScheduleConfigBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<Int64> <>9__0_0; //Field offset: 0x8
		public static ItemReadDelegate<Int64> <>9__1_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadRealmScheduleConfig>b__1_0(IBinaryReadStream stream1, out long value1) { }

		internal void <WriteRealmScheduleConfig>b__0_0(IBinaryWriteStream stream1, long value1) { }

	}


	[Extension]
	public static bool TryReadRealmScheduleConfig(IBinaryReadStream stream0, out RealmScheduleConfig value0) { }

	[Extension]
	public static void WriteRealmScheduleConfig(IBinaryWriteStream stream0, RealmScheduleConfig value) { }

}

