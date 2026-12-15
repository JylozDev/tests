namespace Framework.Http.Selector;

[Nullable(0)]
[NullableContext(1)]
public class FirstPredicateOrDefaultSelector : ISelector<T>
{
	private readonly Func<T, Boolean> _predicate; //Field offset: 0x0

	public FirstPredicateOrDefaultSelector`1(Func<T, Boolean> predicate) { }

	public override T Select(IReadOnlyList<T> items) { }

}

