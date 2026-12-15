namespace Content.ContentWrappers;

public interface IIdentifiedAsset
{

	public string Id
	{
		 get { } //Length: 0
	}

	public string SubAsset
	{
		 get { } //Length: 0
	}

	public string get_Id() { }

	public string get_SubAsset() { }

}

