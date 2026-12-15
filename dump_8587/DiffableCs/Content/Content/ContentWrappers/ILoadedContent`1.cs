namespace Content.ContentWrappers;

public interface ILoadedContent : ILoadedContent
{

	public T Value
	{
		 get { } //Length: 0
	}

	public T get_Value() { }

}

