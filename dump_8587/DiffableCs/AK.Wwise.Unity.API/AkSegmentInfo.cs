//Type is in global namespace

public class AkSegmentInfo : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public float fBarDuration
	{
		 get { } //Length: 173
		 set { } //Length: 189
	}

	public float fBeatDuration
	{
		 get { } //Length: 173
		 set { } //Length: 189
	}

	public float fGridDuration
	{
		 get { } //Length: 173
		 set { } //Length: 189
	}

	public float fGridOffset
	{
		 get { } //Length: 173
		 set { } //Length: 189
	}

	public int iActiveDuration
	{
		 get { } //Length: 173
		 set { } //Length: 186
	}

	public int iCurrentPosition
	{
		 get { } //Length: 173
		 set { } //Length: 186
	}

	public int iPostExitDuration
	{
		 get { } //Length: 173
		 set { } //Length: 186
	}

	public int iPreEntryDuration
	{
		 get { } //Length: 173
		 set { } //Length: 186
	}

	public int iRemainingLookAheadTime
	{
		 get { } //Length: 173
		 set { } //Length: 186
	}

	internal AkSegmentInfo(IntPtr cPtr, bool cMemoryOwn) { }

	public AkSegmentInfo() { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public float get_fBarDuration() { }

	public float get_fBeatDuration() { }

	public float get_fGridDuration() { }

	public float get_fGridOffset() { }

	public int get_iActiveDuration() { }

	public int get_iCurrentPosition() { }

	public int get_iPostExitDuration() { }

	public int get_iPreEntryDuration() { }

	public int get_iRemainingLookAheadTime() { }

	internal static IntPtr getCPtr(AkSegmentInfo obj) { }

	public void set_fBarDuration(float value) { }

	public void set_fBeatDuration(float value) { }

	public void set_fGridDuration(float value) { }

	public void set_fGridOffset(float value) { }

	public void set_iActiveDuration(int value) { }

	public void set_iCurrentPosition(int value) { }

	public void set_iPostExitDuration(int value) { }

	public void set_iPreEntryDuration(int value) { }

	public void set_iRemainingLookAheadTime(int value) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

