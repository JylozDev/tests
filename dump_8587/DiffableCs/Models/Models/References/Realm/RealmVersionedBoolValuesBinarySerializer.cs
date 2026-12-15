namespace Models.References.Realm;

[Extension]
public static class RealmVersionedBoolValuesBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<RealmVersionedBoolValue> <>9__0_0; //Field offset: 0x8
		public static ItemReadDelegate<RealmVersionedBoolValue> <>9__1_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadRealmVersionedBoolValues>b__1_0(IBinaryReadStream stream1, out RealmVersionedBoolValue value1) { }

		internal void <WriteRealmVersionedBoolValues>b__0_0(IBinaryWriteStream stream1, RealmVersionedBoolValue value1) { }

	}


	[Extension]
	public static bool TryReadRealmVersionedBoolValues(IBinaryReadStream stream0, out RealmVersionedBoolValues value0) { }

	[Extension]
	public static void WriteRealmVersionedBoolValues(IBinaryWriteStream stream0, RealmVersionedBoolValues value) { }

}

