namespace UI;

internal interface IBox
{

	public object Value
	{
		 get { } //Length: 0
	}

	public object get_Value() { }

	public bool TryAsConvertible(out IConvertible convertible) { }

}

