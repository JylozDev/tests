//Type is in global namespace

public class AkMusicSyncCallbackInfo : AkCallbackInfo
{
	private IntPtr swigCPtr; //Field offset: 0x20

	public AkCallbackType musicSyncType
	{
		 get { } //Length: 77
	}

	public uint playingID
	{
		 get { } //Length: 77
	}

	public float segmentInfo_fBarDuration
	{
		 get { } //Length: 77
	}

	public float segmentInfo_fBeatDuration
	{
		 get { } //Length: 77
	}

	public float segmentInfo_fGridDuration
	{
		 get { } //Length: 77
	}

	public float segmentInfo_fGridOffset
	{
		 get { } //Length: 77
	}

	public int segmentInfo_iActiveDuration
	{
		 get { } //Length: 77
	}

	public int segmentInfo_iCurrentPosition
	{
		 get { } //Length: 77
	}

	public int segmentInfo_iPostExitDuration
	{
		 get { } //Length: 77
	}

	public int segmentInfo_iPreEntryDuration
	{
		 get { } //Length: 77
	}

	public int segmentInfo_iRemainingLookAheadTime
	{
		 get { } //Length: 77
	}

	public string userCueName
	{
		 get { } //Length: 172
	}

	internal AkMusicSyncCallbackInfo(IntPtr cPtr, bool cMemoryOwn) { }

	public AkMusicSyncCallbackInfo() { }

	protected virtual void Dispose(bool disposing) { }

	public AkCallbackType get_musicSyncType() { }

	public uint get_playingID() { }

	public float get_segmentInfo_fBarDuration() { }

	public float get_segmentInfo_fBeatDuration() { }

	public float get_segmentInfo_fGridDuration() { }

	public float get_segmentInfo_fGridOffset() { }

	public int get_segmentInfo_iActiveDuration() { }

	public int get_segmentInfo_iCurrentPosition() { }

	public int get_segmentInfo_iPostExitDuration() { }

	public int get_segmentInfo_iPreEntryDuration() { }

	public int get_segmentInfo_iRemainingLookAheadTime() { }

	public string get_userCueName() { }

	internal static IntPtr getCPtr(AkMusicSyncCallbackInfo obj) { }

	internal virtual void setCPtr(IntPtr cPtr) { }

}

