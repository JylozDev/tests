namespace Content;

public interface INotInstantiateContent : ILoadedContent
{

	public T Value
	{
		 get { } //Length: 0
	}

	public T get_Value() { }

}

