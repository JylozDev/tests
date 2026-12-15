//Type is in global namespace

public class AkMIDIPost : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public AkMIDIEvent midiEvent
	{
		 get { } //Length: 154
		 set { } //Length: 104
	}

	public ulong uOffset
	{
		 get { } //Length: 77
		 set { } //Length: 93
	}

	internal AkMIDIPost(IntPtr cPtr, bool cMemoryOwn) { }

	public AkMIDIPost() { }

	public void Clone(AkMIDIPost other) { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public AkMIDIEvent get_midiEvent() { }

	public ulong get_uOffset() { }

	internal static IntPtr getCPtr(AkMIDIPost obj) { }

	public static int GetSizeOf() { }

	public void set_midiEvent(AkMIDIEvent value) { }

	public void set_uOffset(ulong value) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

