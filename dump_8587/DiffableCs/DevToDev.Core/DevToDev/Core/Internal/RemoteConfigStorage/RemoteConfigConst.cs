namespace DevToDev.Core.Internal.RemoteConfigStorage;

internal struct RemoteConfigConst
{
	public const string APref = "DTD_Active_"; //Field offset: 0x0
	public const string DPref = "DTD_Default_"; //Field offset: 0x0
	public const string New = "NewConfig"; //Field offset: 0x0
	public const string Active = "ActiveConfig"; //Field offset: 0x0
	public const string NewTestConfig = "NewTestConfig"; //Field offset: 0x0
	public const string ActiveTestConfig = "ActiveTestConfig"; //Field offset: 0x0
	public const string DeviceCounting = "DeviceCounting"; //Field offset: 0x0
	public const string DevToDevRemotes = "devtodev_remotes"; //Field offset: 0x0
	public readonly int ASize; //Field offset: 0x0
	public readonly int DSize; //Field offset: 0x4

	public RemoteConfigConst(bool _) { }

}

