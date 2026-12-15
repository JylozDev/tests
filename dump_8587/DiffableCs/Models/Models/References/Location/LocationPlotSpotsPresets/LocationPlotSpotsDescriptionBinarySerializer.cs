namespace Models.References.Location.LocationPlotSpotsPresets;

[Extension]
public static class LocationPlotSpotsDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<PlotSpotOrientedPoint> <>9__0_0; //Field offset: 0x8
		public static ItemWriteDelegate<Int32> <>9__0_2; //Field offset: 0x10
		public static ItemWriteDelegate<Int32[]> <>9__0_1; //Field offset: 0x18
		public static ItemReadDelegate<PlotSpotOrientedPoint> <>9__1_0; //Field offset: 0x20
		public static ItemReadDelegate<Int32> <>9__1_2; //Field offset: 0x28
		public static ItemReadDelegate<Int32[]> <>9__1_1; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal bool <TryReadLocationPlotSpotsDescription>b__1_0(IBinaryReadStream stream1, out PlotSpotOrientedPoint value1) { }

		internal bool <TryReadLocationPlotSpotsDescription>b__1_1(IBinaryReadStream stream1, out Int32[] value1) { }

		internal bool <TryReadLocationPlotSpotsDescription>b__1_2(IBinaryReadStream stream2, out int value2) { }

		internal void <WriteLocationPlotSpotsDescription>b__0_0(IBinaryWriteStream stream1, PlotSpotOrientedPoint value1) { }

		internal void <WriteLocationPlotSpotsDescription>b__0_1(IBinaryWriteStream stream1, Int32[] value1) { }

		internal void <WriteLocationPlotSpotsDescription>b__0_2(IBinaryWriteStream stream2, int value2) { }

	}


	[Extension]
	public static bool TryReadLocationPlotSpotsDescription(IBinaryReadStream stream0, out LocationPlotSpotsDescription value0) { }

	[Extension]
	public static void WriteLocationPlotSpotsDescription(IBinaryWriteStream stream0, LocationPlotSpotsDescription value) { }

}

