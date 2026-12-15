namespace Content.ContentWrappers;

public interface ILoadedContent
{

	public bool IsLoaded
	{
		 get { } //Length: 0
	}

	public float PercentComplete
	{
		 get { } //Length: 0
	}

	public bool get_IsLoaded() { }

	public float get_PercentComplete() { }

	public Task Load() { }

	public Task Unload() { }

}

