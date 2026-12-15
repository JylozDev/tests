namespace Models.Physics.Shapes.Data.Hull;

[Extension]
public static class HullShapeDataBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<float3> <>9__0_0; //Field offset: 0x8
		public static ItemWriteDelegate<HullHalfEdgeData> <>9__0_1; //Field offset: 0x10
		public static ItemWriteDelegate<HullFaceData> <>9__0_2; //Field offset: 0x18
		public static ItemWriteDelegate<PlaneData> <>9__0_3; //Field offset: 0x20
		public static ItemReadDelegate<float3> <>9__1_0; //Field offset: 0x28
		public static ItemReadDelegate<HullHalfEdgeData> <>9__1_1; //Field offset: 0x30
		public static ItemReadDelegate<HullFaceData> <>9__1_2; //Field offset: 0x38
		public static ItemReadDelegate<PlaneData> <>9__1_3; //Field offset: 0x40

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadHullShapeData>b__1_0(IBinaryReadStream stream1, out float3 value1) { }

		internal bool <TryReadHullShapeData>b__1_1(IBinaryReadStream stream1, out HullHalfEdgeData value1) { }

		internal bool <TryReadHullShapeData>b__1_2(IBinaryReadStream stream1, out HullFaceData value1) { }

		internal bool <TryReadHullShapeData>b__1_3(IBinaryReadStream stream1, out PlaneData value1) { }

		internal void <WriteHullShapeData>b__0_0(IBinaryWriteStream stream1, float3 value1) { }

		internal void <WriteHullShapeData>b__0_1(IBinaryWriteStream stream1, HullHalfEdgeData value1) { }

		internal void <WriteHullShapeData>b__0_2(IBinaryWriteStream stream1, HullFaceData value1) { }

		internal void <WriteHullShapeData>b__0_3(IBinaryWriteStream stream1, PlaneData value1) { }

	}


	[Extension]
	public static bool TryReadHullShapeData(IBinaryReadStream stream0, out HullShapeData value0) { }

	[Extension]
	public static void WriteHullShapeData(IBinaryWriteStream stream0, HullShapeData value) { }

}

