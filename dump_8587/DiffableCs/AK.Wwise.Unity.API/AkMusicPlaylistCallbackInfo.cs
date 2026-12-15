//Type is in global namespace

public class AkMusicPlaylistCallbackInfo : AkEventCallbackInfo
{
	private IntPtr swigCPtr; //Field offset: 0x28

	public uint playlistID
	{
		 get { } //Length: 77
	}

	public uint uNumPlaylistItems
	{
		 get { } //Length: 77
	}

	public uint uPlaylistItemDone
	{
		 get { } //Length: 77
	}

	public uint uPlaylistSelection
	{
		 get { } //Length: 77
	}

	internal AkMusicPlaylistCallbackInfo(IntPtr cPtr, bool cMemoryOwn) { }

	public AkMusicPlaylistCallbackInfo() { }

	protected virtual void Dispose(bool disposing) { }

	public uint get_playlistID() { }

	public uint get_uNumPlaylistItems() { }

	public uint get_uPlaylistItemDone() { }

	public uint get_uPlaylistSelection() { }

	internal static IntPtr getCPtr(AkMusicPlaylistCallbackInfo obj) { }

	internal virtual void setCPtr(IntPtr cPtr) { }

}

