namespace System.Collections.Immutable;

[NullableContext(1)]
internal interface IBinaryTree : IBinaryTree
{

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public IBinaryTree<T> Left
	{
		 get { } //Length: 0
	}

	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public IBinaryTree<T> Right
	{
		 get { } //Length: 0
	}

	public T Value
	{
		 get { } //Length: 0
	}

	public IBinaryTree<T> get_Left() { }

	public IBinaryTree<T> get_Right() { }

	public T get_Value() { }

}

