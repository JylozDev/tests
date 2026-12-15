//Type is in global namespace

public class AkMIDIEvent : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public byte byAftertouchNote
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public AkMIDICcTypes byCc
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public byte byCcValue
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public byte byChan
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public byte byChanAftertouchValue
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public byte byNoteAftertouchValue
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public byte byOnOffNote
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public byte byProgramNum
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public AkMIDIEventTypes byType
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public byte byValueLsb
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public byte byValueMsb
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public byte byVelocity
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public AkMIDICC Cc
	{
		 get { } //Length: 154
		 set { } //Length: 104
	}

	public AkMIDIChannelAftertouch ChanAftertouch
	{
		 get { } //Length: 154
		 set { } //Length: 104
	}

	public AkMIDIGen Gen
	{
		 get { } //Length: 154
		 set { } //Length: 104
	}

	public AkMIDINoteAftertouch NoteAftertouch
	{
		 get { } //Length: 154
		 set { } //Length: 104
	}

	public AkMIDINote NoteOnOff
	{
		 get { } //Length: 154
		 set { } //Length: 104
	}

	public AkMIDIPitchbend PitchBend
	{
		 get { } //Length: 154
		 set { } //Length: 104
	}

	public AkMIDIProgramChange ProgramChange
	{
		 get { } //Length: 154
		 set { } //Length: 104
	}

	public uint uArg
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public ushort uCmd
	{
		 get { } //Length: 77
		 set { } //Length: 93
	}

	public AkMIDIWwiseCmd WwiseCmd
	{
		 get { } //Length: 154
		 set { } //Length: 104
	}

	internal AkMIDIEvent(IntPtr cPtr, bool cMemoryOwn) { }

	public AkMIDIEvent() { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public byte get_byAftertouchNote() { }

	public AkMIDICcTypes get_byCc() { }

	public byte get_byCcValue() { }

	public byte get_byChan() { }

	public byte get_byChanAftertouchValue() { }

	public byte get_byNoteAftertouchValue() { }

	public byte get_byOnOffNote() { }

	public byte get_byProgramNum() { }

	public AkMIDIEventTypes get_byType() { }

	public byte get_byValueLsb() { }

	public byte get_byValueMsb() { }

	public byte get_byVelocity() { }

	public AkMIDICC get_Cc() { }

	public AkMIDIChannelAftertouch get_ChanAftertouch() { }

	public AkMIDIGen get_Gen() { }

	public AkMIDINoteAftertouch get_NoteAftertouch() { }

	public AkMIDINote get_NoteOnOff() { }

	public AkMIDIPitchbend get_PitchBend() { }

	public AkMIDIProgramChange get_ProgramChange() { }

	public uint get_uArg() { }

	public ushort get_uCmd() { }

	public AkMIDIWwiseCmd get_WwiseCmd() { }

	internal static IntPtr getCPtr(AkMIDIEvent obj) { }

	public void set_byAftertouchNote(byte value) { }

	public void set_byCc(AkMIDICcTypes value) { }

	public void set_byCcValue(byte value) { }

	public void set_byChan(byte value) { }

	public void set_byChanAftertouchValue(byte value) { }

	public void set_byNoteAftertouchValue(byte value) { }

	public void set_byOnOffNote(byte value) { }

	public void set_byProgramNum(byte value) { }

	public void set_byType(AkMIDIEventTypes value) { }

	public void set_byValueLsb(byte value) { }

	public void set_byValueMsb(byte value) { }

	public void set_byVelocity(byte value) { }

	public void set_Cc(AkMIDICC value) { }

	public void set_ChanAftertouch(AkMIDIChannelAftertouch value) { }

	public void set_Gen(AkMIDIGen value) { }

	public void set_NoteAftertouch(AkMIDINoteAftertouch value) { }

	public void set_NoteOnOff(AkMIDINote value) { }

	public void set_PitchBend(AkMIDIPitchbend value) { }

	public void set_ProgramChange(AkMIDIProgramChange value) { }

	public void set_uArg(uint value) { }

	public void set_uCmd(ushort value) { }

	public void set_WwiseCmd(AkMIDIWwiseCmd value) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

