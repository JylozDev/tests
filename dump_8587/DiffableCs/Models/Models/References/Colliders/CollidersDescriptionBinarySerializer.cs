namespace Models.References.Colliders;

[Extension]
public static class CollidersDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<BoxColliderDescription> <>9__0_0; //Field offset: 0x8
		public static ItemWriteDelegate<TriangleColliderDescription> <>9__0_1; //Field offset: 0x10
		public static ItemWriteDelegate<CapsuleColliderDescription> <>9__0_2; //Field offset: 0x18
		public static ItemWriteDelegate<HullColliderDescription> <>9__0_3; //Field offset: 0x20
		public static ItemWriteDelegate<HullShapeData> <>9__0_4; //Field offset: 0x28
		public static ItemReadDelegate<BoxColliderDescription> <>9__1_0; //Field offset: 0x30
		public static ItemReadDelegate<TriangleColliderDescription> <>9__1_1; //Field offset: 0x38
		public static ItemReadDelegate<CapsuleColliderDescription> <>9__1_2; //Field offset: 0x40
		public static ItemReadDelegate<HullColliderDescription> <>9__1_3; //Field offset: 0x48
		public static ItemReadDelegate<HullShapeData> <>9__1_4; //Field offset: 0x50

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadCollidersDescription>b__1_0(IBinaryReadStream stream1, out BoxColliderDescription value1) { }

		internal bool <TryReadCollidersDescription>b__1_1(IBinaryReadStream stream1, out TriangleColliderDescription value1) { }

		internal bool <TryReadCollidersDescription>b__1_2(IBinaryReadStream stream1, out CapsuleColliderDescription value1) { }

		internal bool <TryReadCollidersDescription>b__1_3(IBinaryReadStream stream1, out HullColliderDescription value1) { }

		internal bool <TryReadCollidersDescription>b__1_4(IBinaryReadStream stream1, out HullShapeData value1) { }

		internal void <WriteCollidersDescription>b__0_0(IBinaryWriteStream stream1, BoxColliderDescription value1) { }

		internal void <WriteCollidersDescription>b__0_1(IBinaryWriteStream stream1, TriangleColliderDescription value1) { }

		internal void <WriteCollidersDescription>b__0_2(IBinaryWriteStream stream1, CapsuleColliderDescription value1) { }

		internal void <WriteCollidersDescription>b__0_3(IBinaryWriteStream stream1, HullColliderDescription value1) { }

		internal void <WriteCollidersDescription>b__0_4(IBinaryWriteStream stream1, HullShapeData value1) { }

	}


	[Extension]
	public static bool TryReadCollidersDescription(IBinaryReadStream stream0, out CollidersDescription value0) { }

	[Extension]
	public static void WriteCollidersDescription(IBinaryWriteStream stream0, CollidersDescription value) { }

}

