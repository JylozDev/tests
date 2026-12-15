namespace Tripolygon.UModeler.Models;

internal sealed class DependencyEventAttributeCollection : DependencyAttributeCollectionBase<DependencyEventAttribute>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static MatchEvaluator <>9__6_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <GetPreferredMethodName>b__6_0(Match m) { }

	}

	private static readonly Dictionary<Type, DependencyEventAttributeCollection> instanceByType; //Field offset: 0x0

	private static DependencyEventAttributeCollection() { }

	private DependencyEventAttributeCollection(Type type, DependencyEventAttributeCollection parent) { }

	public static DependencyEventAttributeCollection Get(Type type) { }

	private static string GetPreferredMethodName(DependencyEventAttribute attribute) { }

	protected virtual void OnValidate(DependencyEventAttribute attribute, MemberInfo memberInfo) { }

	private static void Validate(DependencyEventAttribute attribute, MemberInfo memberInfo) { }

	private static void ValidateMethodInfo(DependencyEventAttribute attribute, MethodInfo methodInfo) { }

}

