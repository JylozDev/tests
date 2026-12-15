namespace Models.Physics.Shapes.Compound;

[Extension]
public static class CompoundShapeBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<CompoundShapeBoxItem> <>9__0_0; //Field offset: 0x8
		public static ItemWriteDelegate<CompoundShapeRoundedBoxItem> <>9__0_1; //Field offset: 0x10
		public static ItemWriteDelegate<CompoundShapeHullItem> <>9__0_2; //Field offset: 0x18
		public static ItemReadDelegate<CompoundShapeBoxItem> <>9__1_0; //Field offset: 0x20
		public static ItemReadDelegate<CompoundShapeRoundedBoxItem> <>9__1_1; //Field offset: 0x28
		public static ItemReadDelegate<CompoundShapeHullItem> <>9__1_2; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadCompoundShape>b__1_0(IBinaryReadStream stream1, out CompoundShapeBoxItem value1) { }

		internal bool <TryReadCompoundShape>b__1_1(IBinaryReadStream stream1, out CompoundShapeRoundedBoxItem value1) { }

		internal bool <TryReadCompoundShape>b__1_2(IBinaryReadStream stream1, out CompoundShapeHullItem value1) { }

		internal void <WriteCompoundShape>b__0_0(IBinaryWriteStream stream1, CompoundShapeBoxItem value1) { }

		internal void <WriteCompoundShape>b__0_1(IBinaryWriteStream stream1, CompoundShapeRoundedBoxItem value1) { }

		internal void <WriteCompoundShape>b__0_2(IBinaryWriteStream stream1, CompoundShapeHullItem value1) { }

	}


	[Extension]
	public static bool TryReadCompoundShape(IBinaryReadStream stream0, out CompoundShape value0) { }

	[Extension]
	public static void WriteCompoundShape(IBinaryWriteStream stream0, CompoundShape value) { }

}

