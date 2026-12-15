namespace Tripolygon.UModeler.Models;

public static class ResourceUtility
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal IEnumerable<Type> <.cctor>b__1_0(Assembly assembly) { }

		internal <>f__AnonymousType3<Assembly, Type> <.cctor>b__1_1(Assembly assembly, Type type) { }

		internal bool <.cctor>b__1_2(<>f__AnonymousType3<Assembly, Type> <>h__TransparentIdentifier0) { }

		internal <>f__AnonymousType4<<>f__AnonymousType3`2<Assembly, Type>, ResourceResolverAttribute> <.cctor>b__1_3(<>f__AnonymousType3<Assembly, Type> <>h__TransparentIdentifier0) { }

		internal bool <.cctor>b__1_4(<>f__AnonymousType4<<>f__AnonymousType3`2<Assembly, Type>, ResourceResolverAttribute> <>h__TransparentIdentifier1) { }

		internal IResourceResolver <.cctor>b__1_5(<>f__AnonymousType4<<>f__AnonymousType3`2<Assembly, Type>, ResourceResolverAttribute> <>h__TransparentIdentifier1) { }

	}

	private static readonly IResourceResolver[] resolvers; //Field offset: 0x0

	private static ResourceUtility() { }

	public static object Load(string resourcePath, Type resourceType) { }

	public static T Load(string resourcePath) { }

}

