namespace System.Collections.Generic;

public interface ISet : ICollection<T>, IEnumerable<T>, IEnumerable
{

	public bool Add(T item) { }

	public void ExceptWith(IEnumerable<T> other) { }

	public void IntersectWith(IEnumerable<T> other) { }

	public void SymmetricExceptWith(IEnumerable<T> other) { }

	public void UnionWith(IEnumerable<T> other) { }

}

