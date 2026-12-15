namespace Models.References.Character;

[Extension]
public static class SkeletonHitBoxConfigBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<SkeletonHitBoxSphereDescription> <>9__0_0; //Field offset: 0x8
		public static ItemWriteDelegate<SkeletonHitBoxCapsuleDescription> <>9__0_1; //Field offset: 0x10
		public static ItemReadDelegate<SkeletonHitBoxSphereDescription> <>9__1_0; //Field offset: 0x18
		public static ItemReadDelegate<SkeletonHitBoxCapsuleDescription> <>9__1_1; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadSkeletonHitBoxConfig>b__1_0(IBinaryReadStream stream1, out SkeletonHitBoxSphereDescription value1) { }

		internal bool <TryReadSkeletonHitBoxConfig>b__1_1(IBinaryReadStream stream1, out SkeletonHitBoxCapsuleDescription value1) { }

		internal void <WriteSkeletonHitBoxConfig>b__0_0(IBinaryWriteStream stream1, SkeletonHitBoxSphereDescription value1) { }

		internal void <WriteSkeletonHitBoxConfig>b__0_1(IBinaryWriteStream stream1, SkeletonHitBoxCapsuleDescription value1) { }

	}


	[Extension]
	public static bool TryReadSkeletonHitBoxConfig(IBinaryReadStream stream0, out SkeletonHitBoxConfig value0) { }

	[Extension]
	public static void WriteSkeletonHitBoxConfig(IBinaryWriteStream stream0, SkeletonHitBoxConfig value) { }

}

