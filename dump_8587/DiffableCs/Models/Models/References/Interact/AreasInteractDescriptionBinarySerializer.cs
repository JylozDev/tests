namespace Models.References.Interact;

[Extension]
public static class AreasInteractDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<OBB> <>9__0_0; //Field offset: 0x8
		public static ItemReadDelegate<OBB> <>9__1_0; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadAreasInteractDescription>b__1_0(IBinaryReadStream stream1, out OBB value1) { }

		internal void <WriteAreasInteractDescription>b__0_0(IBinaryWriteStream stream1, OBB value1) { }

	}


	[Extension]
	public static bool TryReadAreasInteractDescription(IBinaryReadStream stream0, out AreasInteractDescription value0) { }

	[Extension]
	public static void WriteAreasInteractDescription(IBinaryWriteStream stream0, AreasInteractDescription value) { }

}

