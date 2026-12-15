namespace Models.References.HoldingCell;

[Extension]
public static class HoldingCellDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<OrientedPoint> <>9__0_0; //Field offset: 0x8
		public static ItemWriteDelegate<OrientedPoint> <>9__0_1; //Field offset: 0x10
		public static ItemReadDelegate<OrientedPoint> <>9__1_0; //Field offset: 0x18
		public static ItemReadDelegate<OrientedPoint> <>9__1_1; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadHoldingCellDescription>b__1_0(IBinaryReadStream stream1, out OrientedPoint value1) { }

		internal bool <TryReadHoldingCellDescription>b__1_1(IBinaryReadStream stream1, out OrientedPoint value1) { }

		internal void <WriteHoldingCellDescription>b__0_0(IBinaryWriteStream stream1, OrientedPoint value1) { }

		internal void <WriteHoldingCellDescription>b__0_1(IBinaryWriteStream stream1, OrientedPoint value1) { }

	}


	[Extension]
	public static bool TryReadHoldingCellDescription(IBinaryReadStream stream0, out HoldingCellDescription value0) { }

	[Extension]
	public static void WriteHoldingCellDescription(IBinaryWriteStream stream0, HoldingCellDescription value) { }

}

