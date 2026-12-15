namespace Tripolygon.UModelerX.Runtime;

public static class UMXAssemblyTypeCache
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Type, Boolean> <>9__9_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <GetAllTypesNoLock>b__9_0(Type t) { }

	}

	private static readonly object _lock; //Field offset: 0x0
	private static Assembly[] _assemblies; //Field offset: 0x8
	private static Type[] _allTypes; //Field offset: 0x10
	private static Dictionary<String, Type> _typeByFullName; //Field offset: 0x18

	private static UMXAssemblyTypeCache() { }

	public static Type FindType(string fullName) { }

	private static Type[] GetAllTypesNoLock() { }

	private static Assembly[] GetAssembliesNoLock() { }

	public static void Invalidate() { }

	private static void OnAssemblyLoad(object sender, AssemblyLoadEventArgs args) { }

}

