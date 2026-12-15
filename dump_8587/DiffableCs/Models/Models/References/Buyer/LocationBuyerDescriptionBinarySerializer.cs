namespace Models.References.Buyer;

[Extension]
public static class LocationBuyerDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<PhysicsBodyId> <>9__0_0; //Field offset: 0x8
		public static ItemReadDelegate<PhysicsBodyId> <>9__1_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadLocationBuyerDescription>b__1_0(IBinaryReadStream stream1, out PhysicsBodyId value1) { }

		internal void <WriteLocationBuyerDescription>b__0_0(IBinaryWriteStream stream1, PhysicsBodyId value1) { }

	}


	[Extension]
	public static bool TryReadLocationBuyerDescription(IBinaryReadStream stream0, out LocationBuyerDescription value0) { }

	[Extension]
	public static void WriteLocationBuyerDescription(IBinaryWriteStream stream0, LocationBuyerDescription value) { }

}

