namespace System.Collections.Generic;

[NullableContext(1)]
internal interface IHashKeyCollection
{

	public IEqualityComparer<TKey> KeyComparer
	{
		 get { } //Length: 0
	}

	public IEqualityComparer<TKey> get_KeyComparer() { }

}

