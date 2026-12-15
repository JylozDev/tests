namespace Models.References.Character;

[Extension]
public static class TransformHitBoxDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<TransformHitBoxSphereDescription> <>9__0_0; //Field offset: 0x8
		public static ItemWriteDelegate<TransformHitBoxCapsuleDescription> <>9__0_1; //Field offset: 0x10
		public static ItemWriteDelegate<TransformHitBoxBoxDescription> <>9__0_2; //Field offset: 0x18
		public static ItemWriteDelegate<TransformHitBoxHullDescription> <>9__0_3; //Field offset: 0x20
		public static ItemReadDelegate<TransformHitBoxSphereDescription> <>9__1_0; //Field offset: 0x28
		public static ItemReadDelegate<TransformHitBoxCapsuleDescription> <>9__1_1; //Field offset: 0x30
		public static ItemReadDelegate<TransformHitBoxBoxDescription> <>9__1_2; //Field offset: 0x38
		public static ItemReadDelegate<TransformHitBoxHullDescription> <>9__1_3; //Field offset: 0x40

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadTransformHitBoxDescription>b__1_0(IBinaryReadStream stream1, out TransformHitBoxSphereDescription value1) { }

		internal bool <TryReadTransformHitBoxDescription>b__1_1(IBinaryReadStream stream1, out TransformHitBoxCapsuleDescription value1) { }

		internal bool <TryReadTransformHitBoxDescription>b__1_2(IBinaryReadStream stream1, out TransformHitBoxBoxDescription value1) { }

		internal bool <TryReadTransformHitBoxDescription>b__1_3(IBinaryReadStream stream1, out TransformHitBoxHullDescription value1) { }

		internal void <WriteTransformHitBoxDescription>b__0_0(IBinaryWriteStream stream1, TransformHitBoxSphereDescription value1) { }

		internal void <WriteTransformHitBoxDescription>b__0_1(IBinaryWriteStream stream1, TransformHitBoxCapsuleDescription value1) { }

		internal void <WriteTransformHitBoxDescription>b__0_2(IBinaryWriteStream stream1, TransformHitBoxBoxDescription value1) { }

		internal void <WriteTransformHitBoxDescription>b__0_3(IBinaryWriteStream stream1, TransformHitBoxHullDescription value1) { }

	}


	[Extension]
	public static bool TryReadTransformHitBoxDescription(IBinaryReadStream stream0, out TransformHitBoxDescription value0) { }

	[Extension]
	public static void WriteTransformHitBoxDescription(IBinaryWriteStream stream0, TransformHitBoxDescription value) { }

}

