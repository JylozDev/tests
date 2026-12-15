namespace DevToDev.Core.Internal.Storages.Entries;

internal sealed class UserParametersInfoEntry : DbModel
{

	public bool ClearMark
	{
		 get { } //Length: 63
		 set { } //Length: 76
	}

	public long UserId
	{
		 get { } //Length: 63
		 set { } //Length: 75
	}

	public UserParametersInfoEntry() { }

	public bool get_ClearMark() { }

	public long get_UserId() { }

	public void set_ClearMark(bool value) { }

	public void set_UserId(long value) { }

}

