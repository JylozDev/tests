namespace Tripolygon.UModeler.Models;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"order", "memberInfo"})]
internal sealed class DependencyTargetCollection : SortedCollection<ValueTuple`2<Int32, MemberInfo>>
{

	public DependencyTargetCollection() { }

	private static int Compare(ValueTuple<Int32, MemberInfo> x, ValueTuple<Int32, MemberInfo> y) { }

}

