namespace Tripolygon.UModeler.Models;

internal sealed class DependencyPropertyAttributeCollection : DependencyAttributeCollectionBase<DependencyPropertyAttribute>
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

	private static readonly Dictionary<Type, DependencyPropertyAttributeCollection> instanceByType; //Field offset: 0x0

	private static DependencyPropertyAttributeCollection() { }

	private DependencyPropertyAttributeCollection(Type type, DependencyPropertyAttributeCollection parent) { }

	public static DependencyPropertyAttributeCollection Get(Type type) { }

	private static string GetPreferredMethodName(DependencyPropertyAttribute attribute) { }

	protected virtual void OnValidate(DependencyPropertyAttribute attribute, MemberInfo memberInfo) { }

	private static void Validate(DependencyPropertyAttribute attribute, MemberInfo memberInfo) { }

	private static void ValidateMethodInfo(DependencyPropertyAttribute attribute, MethodInfo methodInfo) { }

}

