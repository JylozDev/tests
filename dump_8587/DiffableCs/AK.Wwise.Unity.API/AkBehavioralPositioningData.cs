//Type is in global namespace

public class AkBehavioralPositioningData : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public float center
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public bool enableHeightSpread
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public float panBF
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public float panDU
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public float panLR
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public float panSpatMix
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public AkSpeakerPanningType panType
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public Ak3DSpatializationMode spatMode
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	internal AkBehavioralPositioningData(IntPtr cPtr, bool cMemoryOwn) { }

	public AkBehavioralPositioningData() { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public float get_center() { }

	public bool get_enableHeightSpread() { }

	public float get_panBF() { }

	public float get_panDU() { }

	public float get_panLR() { }

	public float get_panSpatMix() { }

	public AkSpeakerPanningType get_panType() { }

	public Ak3DSpatializationMode get_spatMode() { }

	internal static IntPtr getCPtr(AkBehavioralPositioningData obj) { }

	public void set_center(float value) { }

	public void set_enableHeightSpread(bool value) { }

	public void set_panBF(float value) { }

	public void set_panDU(float value) { }

	public void set_panLR(float value) { }

	public void set_panSpatMix(float value) { }

	public void set_panType(AkSpeakerPanningType value) { }

	public void set_spatMode(Ak3DSpatializationMode value) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

