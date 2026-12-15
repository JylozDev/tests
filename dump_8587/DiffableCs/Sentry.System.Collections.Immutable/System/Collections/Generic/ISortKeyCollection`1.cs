namespace System.Collections.Generic;

[NullableContext(1)]
internal interface ISortKeyCollection
{

	public IComparer<TKey> KeyComparer
	{
		 get { } //Length: 0
	}

	public IComparer<TKey> get_KeyComparer() { }

}

