namespace Models.Utils.Data.Option;

public class Options
{
	private byte _any; //Field offset: 0x10
	private int _count; //Field offset: 0x14

	public byte Any
	{
		 get { } //Length: 5
	}

	public byte Next
	{
		 get { } //Length: 28
	}

	public Options() { }

	public byte get_Any() { }

	public byte get_Next() { }

}

