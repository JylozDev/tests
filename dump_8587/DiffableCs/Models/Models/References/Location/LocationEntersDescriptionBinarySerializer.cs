namespace Models.References.Location;

[Extension]
public static class LocationEntersDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<LocationEnterGroupDescription> <>9__0_0; //Field offset: 0x8
		public static ItemWriteDelegate<OrientedPoint> <>9__0_1; //Field offset: 0x10
		public static ItemWriteDelegate<LocationEnterPoint> <>9__0_2; //Field offset: 0x18
		public static ItemWriteDelegate<LocationEnterPoint> <>9__0_3; //Field offset: 0x20
		public static ItemWriteDelegate<LocationEnterGroupDescription> <>9__0_4; //Field offset: 0x28
		public static ItemWriteDelegate<Int32> <>9__0_6; //Field offset: 0x30
		public static ItemWriteDelegate<Int32[]> <>9__0_5; //Field offset: 0x38
		public static ItemReadDelegate<LocationEnterGroupDescription> <>9__1_0; //Field offset: 0x40
		public static ItemReadDelegate<OrientedPoint> <>9__1_1; //Field offset: 0x48
		public static ItemReadDelegate<LocationEnterPoint> <>9__1_2; //Field offset: 0x50
		public static ItemReadDelegate<LocationEnterPoint> <>9__1_3; //Field offset: 0x58
		public static ItemReadDelegate<LocationEnterGroupDescription> <>9__1_4; //Field offset: 0x60
		public static ItemReadDelegate<Int32> <>9__1_6; //Field offset: 0x68
		public static ItemReadDelegate<Int32[]> <>9__1_5; //Field offset: 0x70

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadLocationEntersDescription>b__1_0(IBinaryReadStream stream1, out LocationEnterGroupDescription value1) { }

		internal bool <TryReadLocationEntersDescription>b__1_1(IBinaryReadStream stream1, out OrientedPoint value1) { }

		internal bool <TryReadLocationEntersDescription>b__1_2(IBinaryReadStream stream1, out LocationEnterPoint value1) { }

		internal bool <TryReadLocationEntersDescription>b__1_3(IBinaryReadStream stream1, out LocationEnterPoint value1) { }

		internal bool <TryReadLocationEntersDescription>b__1_4(IBinaryReadStream stream1, out LocationEnterGroupDescription value1) { }

		internal bool <TryReadLocationEntersDescription>b__1_5(IBinaryReadStream stream1, out Int32[] value1) { }

		internal bool <TryReadLocationEntersDescription>b__1_6(IBinaryReadStream stream2, out int value2) { }

		internal void <WriteLocationEntersDescription>b__0_0(IBinaryWriteStream stream1, LocationEnterGroupDescription value1) { }

		internal void <WriteLocationEntersDescription>b__0_1(IBinaryWriteStream stream1, OrientedPoint value1) { }

		internal void <WriteLocationEntersDescription>b__0_2(IBinaryWriteStream stream1, LocationEnterPoint value1) { }

		internal void <WriteLocationEntersDescription>b__0_3(IBinaryWriteStream stream1, LocationEnterPoint value1) { }

		internal void <WriteLocationEntersDescription>b__0_4(IBinaryWriteStream stream1, LocationEnterGroupDescription value1) { }

		internal void <WriteLocationEntersDescription>b__0_5(IBinaryWriteStream stream1, Int32[] value1) { }

		internal void <WriteLocationEntersDescription>b__0_6(IBinaryWriteStream stream2, int value2) { }

	}


	[Extension]
	public static bool TryReadLocationEntersDescription(IBinaryReadStream stream0, out LocationEntersDescription value0) { }

	[Extension]
	public static void WriteLocationEntersDescription(IBinaryWriteStream stream0, LocationEntersDescription value) { }

}

