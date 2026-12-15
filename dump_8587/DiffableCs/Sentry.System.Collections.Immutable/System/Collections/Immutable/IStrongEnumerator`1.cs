namespace System.Collections.Immutable;

[NullableContext(1)]
internal interface IStrongEnumerator
{

	public T Current
	{
		 get { } //Length: 0
	}

	public T get_Current() { }

	public bool MoveNext() { }

}

