namespace Models.References;

[Extension]
public static class LocationSettlementCashDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<PhysicsBodyId> <>9__0_0; //Field offset: 0x8
		public static ItemWriteDelegate<PhysicsBodyId> <>9__0_1; //Field offset: 0x10
		public static ItemWriteDelegate<PhysicsBodyId> <>9__0_2; //Field offset: 0x18
		public static ItemReadDelegate<PhysicsBodyId> <>9__1_0; //Field offset: 0x20
		public static ItemReadDelegate<PhysicsBodyId> <>9__1_1; //Field offset: 0x28
		public static ItemReadDelegate<PhysicsBodyId> <>9__1_2; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadLocationSettlementCashDescription>b__1_0(IBinaryReadStream stream1, out PhysicsBodyId value1) { }

		internal bool <TryReadLocationSettlementCashDescription>b__1_1(IBinaryReadStream stream1, out PhysicsBodyId value1) { }

		internal bool <TryReadLocationSettlementCashDescription>b__1_2(IBinaryReadStream stream1, out PhysicsBodyId value1) { }

		internal void <WriteLocationSettlementCashDescription>b__0_0(IBinaryWriteStream stream1, PhysicsBodyId value1) { }

		internal void <WriteLocationSettlementCashDescription>b__0_1(IBinaryWriteStream stream1, PhysicsBodyId value1) { }

		internal void <WriteLocationSettlementCashDescription>b__0_2(IBinaryWriteStream stream1, PhysicsBodyId value1) { }

	}


	[Extension]
	public static bool TryReadLocationSettlementCashDescription(IBinaryReadStream stream0, out LocationSettlementCashDescription value0) { }

	[Extension]
	public static void WriteLocationSettlementCashDescription(IBinaryWriteStream stream0, LocationSettlementCashDescription value) { }

}

