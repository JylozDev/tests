namespace System.Collections.Immutable;

[NullableContext(2)]
internal interface IBinaryTree
{

	public int Count
	{
		 get { } //Length: 0
	}

	public int Height
	{
		 get { } //Length: 0
	}

	public bool IsEmpty
	{
		 get { } //Length: 0
	}

	public IBinaryTree Left
	{
		 get { } //Length: 0
	}

	public IBinaryTree Right
	{
		 get { } //Length: 0
	}

	public int get_Count() { }

	public int get_Height() { }

	public bool get_IsEmpty() { }

	public IBinaryTree get_Left() { }

	public IBinaryTree get_Right() { }

}

