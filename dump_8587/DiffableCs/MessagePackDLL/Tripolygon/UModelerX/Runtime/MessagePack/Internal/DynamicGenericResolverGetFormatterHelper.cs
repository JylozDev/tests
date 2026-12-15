namespace Tripolygon.UModelerX.Runtime.MessagePack.Internal;

internal static class DynamicGenericResolverGetFormatterHelper
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Type, Boolean> <>9__1_2; //Field offset: 0x8
		public static Func<ConstructorInfo, Boolean> <>9__1_3; //Field offset: 0x10
		public static Func<Type, Boolean> <>9__1_4; //Field offset: 0x18
		public static Func<ConstructorInfo, Boolean> <>9__1_5; //Field offset: 0x20
		public static Func<ConstructorInfo, Boolean> <>9__1_0; //Field offset: 0x28
		public static Func<ConstructorInfo, Boolean> <>9__1_1; //Field offset: 0x30

		private static <>c() { }

		public <>c() { }

		internal bool <GetFormatter>b__1_0(ConstructorInfo x) { }

		internal bool <GetFormatter>b__1_1(ConstructorInfo x) { }

		internal bool <GetFormatter>b__1_2(Type x) { }

		internal bool <GetFormatter>b__1_3(ConstructorInfo x) { }

		internal bool <GetFormatter>b__1_4(Type x) { }

		internal bool <GetFormatter>b__1_5(ConstructorInfo x) { }

	}

	private static readonly Dictionary<Type, Type> formatterMap; //Field offset: 0x0

	private static DynamicGenericResolverGetFormatterHelper() { }

	private static object CreateInstance(Type genericType, Type[] genericTypeArguments, Object[] arguments) { }

	internal static object GetFormatter(Type t) { }

}

