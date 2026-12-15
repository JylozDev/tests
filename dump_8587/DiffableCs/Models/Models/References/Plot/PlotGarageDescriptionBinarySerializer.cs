namespace Models.References.Plot;

[Extension]
public static class PlotGarageDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c__0
	{
		public static readonly <>c__0<T> <>9; //Field offset: 0x0
		public static ItemWriteDelegate<T> <>9__0_0; //Field offset: 0x0
		public static ItemWriteDelegate<PlotGarageSlotDescription> <>9__0_1; //Field offset: 0x0

		private static <>c__0`1() { }

		public <>c__0`1() { }

		internal void <WritePlotGarageDescription>b__0_0(IBinaryWriteStream stream1, T key1) { }

		internal void <WritePlotGarageDescription>b__0_1(IBinaryWriteStream stream1, PlotGarageSlotDescription value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__2
	{
		public static readonly <>c__2<T> <>9; //Field offset: 0x0
		public static ItemReadDelegate<PlotGarageSlotDescription> <>9__2_1; //Field offset: 0x0
		public static Func<Func`1<T>, T> <>9__2_3; //Field offset: 0x0
		public static Func<PlotGarageSlotDescription, PlotGarageSlotDescription> <>9__2_4; //Field offset: 0x0

		private static <>c__2`1() { }

		public <>c__2`1() { }

		internal bool <TryReadLazy>b__2_1(IBinaryReadStream stream1, out PlotGarageSlotDescription value1) { }

		internal T <TryReadLazy>b__2_3(Func<T> key1) { }

		internal PlotGarageSlotDescription <TryReadLazy>b__2_4(PlotGarageSlotDescription value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public ReadOnlyEnum<T> TEnum; //Field offset: 0x0
		public IReadOnlyDictionary<Func`1<T>, PlotGarageSlotDescription> temp; //Field offset: 0x0

		public <>c__DisplayClass2_0`1() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<T>& key1) { }

		internal IReadOnlyDictionary<T, PlotGarageSlotDescription> <TryReadLazy>b__2() { }

	}


	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<T> TEnum, out Lazy<IReadOnlyDictionary`2<T, PlotGarageSlotDescription>>& value0) { }

	[Extension]
	public static bool TryReadPlotGarageDescription(IBinaryReadStream stream0, ReadOnlyEnum<T> TEnum, out PlotGarageDescription<T>& value0) { }

	[Extension]
	public static void WritePlotGarageDescription(IBinaryWriteStream stream0, PlotGarageDescription<T> value) { }

}

