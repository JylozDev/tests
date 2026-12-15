namespace Content.ContentWrappers;

public interface ILoadedContentScope
{

	public ILoadedContent[] Content
	{
		 get { } //Length: 0
	}

	public ILoadedContent[] get_Content() { }

}

