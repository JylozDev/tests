namespace Unity.Properties;

public static class TypeConversion
{
	private static class PrimitiveConverters
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0
			public static TypeConverter<String, Guid> <>9__0_0; //Field offset: 0x8

			private static <>c() { }

			public <>c() { }

			internal Guid <Register>b__0_0(ref string g) { }

		}


		public static void Register() { }

	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	public static class PrimitivesConverters
	{

		private static TDestination DoConvert(ref bool source) { }

		private static TDestination DoConvert(ref byte source) { }

		private static TDestination DoConvert(ref char source) { }

		private static TDestination DoConvert(ref double source) { }

		private static TDestination DoConvert(ref short source) { }

		private static TDestination DoConvert(ref int source) { }

		private static TDestination DoConvert(ref long source) { }

		private static TDestination DoConvert(ref sbyte source) { }

		private static TDestination DoConvert(ref float source) { }

		private static TDestination DoConvert(ref string source) { }

		private static TDestination DoConvert(ref ushort source) { }

		private static TDestination DoConvert(ref uint source) { }

		private static TDestination DoConvert(ref ulong source) { }

		public static bool TryConvertPrimitiveOrString(ref TSource source, out TDestination destination) { }

	}

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	public struct Unsafe
	{

		public static void LazyRegister(Type source, Type destination, Func<Delegate> getConverterDelegate) { }

	}

	private static readonly ConversionRegistry s_GlobalConverters; //Field offset: 0x0

	private static TypeConversion() { }

	private static bool IsNumericType(Type t) { }

	public static bool TryConvert(ref TSource source, out TDestination destination) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static bool TryConvert(in ConversionRegistry registry, ref TSource source, out TDestination destination) { }

	private static bool TryConvertEnum(ref TSource source, out TDestination destination) { }

	private static bool TryConvertNullable(ref TSource source, out TDestination destination) { }

	private static bool TryConvertToUnityEngineObject(TSource source, out TDestination destination) { }

}

