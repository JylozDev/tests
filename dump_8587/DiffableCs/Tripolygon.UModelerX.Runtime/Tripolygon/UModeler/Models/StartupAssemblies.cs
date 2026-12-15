namespace Tripolygon.UModeler.Models;

public static class StartupAssemblies
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<AssemblyName, String> <>9__1_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <.cctor>b__1_1(AssemblyName item) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public string currentAssemblyName; //Field offset: 0x10

		public <>c__DisplayClass1_0() { }

		internal bool <.cctor>b__0(Assembly assembly) { }

	}

	private static readonly HashSet<Assembly> assemblies; //Field offset: 0x0

	public static IEnumerable<Assembly> Items
	{
		 get { } //Length: 78
	}

	private static StartupAssemblies() { }

	public static IEnumerable<Assembly> get_Items() { }

}

