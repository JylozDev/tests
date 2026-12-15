namespace Tripolygon.UModeler.UI;

internal sealed class ApplicationServiceCollection : OrderedDictionary, IDisposable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Assembly, IEnumerable`1<Type>> <>9__2_0; //Field offset: 0x8
		public static Func<Assembly, Type, <>f__AnonymousType3`2<Assembly, Type>> <>9__2_1; //Field offset: 0x10
		public static Func<<>f__AnonymousType3`2<Assembly, Type>, Boolean> <>9__2_2; //Field offset: 0x18
		public static Func<<>f__AnonymousType3`2<Assembly, Type>, <>f__AnonymousType4`2<<>f__AnonymousType3`2<Assembly, Type>, ApplicationServiceAttribute>> <>9__2_3; //Field offset: 0x20
		public static Func<<>f__AnonymousType4`2<<>f__AnonymousType3`2<Assembly, Type>, ApplicationServiceAttribute>, Boolean> <>9__2_4; //Field offset: 0x28
		public static Func<<>f__AnonymousType4`2<<>f__AnonymousType3`2<Assembly, Type>, ApplicationServiceAttribute>, Boolean> <>9__2_6; //Field offset: 0x30
		public static Func<<>f__AnonymousType4`2<<>f__AnonymousType3`2<Assembly, Type>, ApplicationServiceAttribute>, Int32> <>9__2_7; //Field offset: 0x38
		public static Func<<>f__AnonymousType4`2<<>f__AnonymousType3`2<Assembly, Type>, ApplicationServiceAttribute>, <>f__AnonymousType12`2<ApplicationServiceAttribute, Type>> <>9__2_8; //Field offset: 0x40

		private static <>c() { }

		public <>c() { }

		internal IEnumerable<Type> <.ctor>b__2_0(Assembly assembly) { }

		internal <>f__AnonymousType3<Assembly, Type> <.ctor>b__2_1(Assembly assembly, Type type) { }

		internal bool <.ctor>b__2_2(<>f__AnonymousType3<Assembly, Type> <>h__TransparentIdentifier0) { }

		internal <>f__AnonymousType4<<>f__AnonymousType3`2<Assembly, Type>, ApplicationServiceAttribute> <.ctor>b__2_3(<>f__AnonymousType3<Assembly, Type> <>h__TransparentIdentifier0) { }

		internal bool <.ctor>b__2_4(<>f__AnonymousType4<<>f__AnonymousType3`2<Assembly, Type>, ApplicationServiceAttribute> <>h__TransparentIdentifier1) { }

		internal bool <.ctor>b__2_6(<>f__AnonymousType4<<>f__AnonymousType3`2<Assembly, Type>, ApplicationServiceAttribute> <>h__TransparentIdentifier1) { }

		internal int <.ctor>b__2_7(<>f__AnonymousType4<<>f__AnonymousType3`2<Assembly, Type>, ApplicationServiceAttribute> <>h__TransparentIdentifier1) { }

		internal <>f__AnonymousType12<ApplicationServiceAttribute, Type> <.ctor>b__2_8(<>f__AnonymousType4<<>f__AnonymousType3`2<Assembly, Type>, ApplicationServiceAttribute> <>h__TransparentIdentifier1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public Application application; //Field offset: 0x10

		public <>c__DisplayClass2_0() { }

		internal bool <.ctor>b__5(<>f__AnonymousType4<<>f__AnonymousType3`2<Assembly, Type>, ApplicationServiceAttribute> <>h__TransparentIdentifier1) { }

	}

	private readonly Application application; //Field offset: 0x48
	private readonly IApplicationService[] applicationServices; //Field offset: 0x50

	public ApplicationServiceCollection(Application application) { }

	public override void Dispose() { }

	public object GetService(Type serviceType) { }

	private void RegisterElement(IApplicationService service, Type elementService, object instance, bool allowNull) { }

	private void RegisterService(IApplicationService service, Type[] serviceTypes, object instance, bool allowNull) { }

}

