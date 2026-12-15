namespace Framework.Http.Selector;

[NullableContext(1)]
public interface ISelector
{

	public T Select(IReadOnlyList<T> items) { }

}

