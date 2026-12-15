namespace Models.References.MetalDetector;

[Extension]
public static class PhysicsMetalDetectorDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<PhysicBoxDescription> <>9__0_0; //Field offset: 0x8
		public static ItemReadDelegate<PhysicBoxDescription> <>9__1_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadPhysicsMetalDetectorDescription>b__1_0(IBinaryReadStream stream1, out PhysicBoxDescription value1) { }

		internal void <WritePhysicsMetalDetectorDescription>b__0_0(IBinaryWriteStream stream1, PhysicBoxDescription value1) { }

	}


	[Extension]
	public static bool TryReadPhysicsMetalDetectorDescription(IBinaryReadStream stream0, out PhysicsMetalDetectorDescription value0) { }

	[Extension]
	public static void WritePhysicsMetalDetectorDescription(IBinaryWriteStream stream0, PhysicsMetalDetectorDescription value) { }

}

