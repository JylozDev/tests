namespace DevToDev.Core.Internal.Storages.Entries;

internal class DeviceIdentifiersEntry : DbModel
{

	public string DeviceIdentifier
	{
		 get { } //Length: 63
		 set { } //Length: 136
	}

	public string PreviousDeviceIdentifier
	{
		 get { } //Length: 63
		 set { } //Length: 136
	}

	public string Uuid
	{
		 get { } //Length: 63
		 set { } //Length: 136
	}

	public DeviceIdentifiersEntry() { }

	public string get_DeviceIdentifier() { }

	public string get_PreviousDeviceIdentifier() { }

	public string get_Uuid() { }

	public void set_DeviceIdentifier(string value) { }

	public void set_PreviousDeviceIdentifier(string value) { }

	public void set_Uuid(string value) { }

}

