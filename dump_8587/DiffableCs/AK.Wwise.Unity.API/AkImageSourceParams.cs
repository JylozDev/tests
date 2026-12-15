//Type is in global namespace

public class AkImageSourceParams : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public float fDiffraction
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public float fDistanceScalingFactor
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public float fLevel
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public float fOcclusion
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public AkVector64 sourcePosition
	{
		 get { } //Length: 77
		 set { } //Length: 93
	}

	public byte uDiffractionEmitterSide
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public byte uDiffractionListenerSide
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	internal AkImageSourceParams(IntPtr cPtr, bool cMemoryOwn) { }

	public AkImageSourceParams() { }

	public AkImageSourceParams(AkVector64 in_sourcePosition, float in_fDistanceScalingFactor, float in_fLevel) { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public float get_fDiffraction() { }

	public float get_fDistanceScalingFactor() { }

	public float get_fLevel() { }

	public float get_fOcclusion() { }

	public AkVector64 get_sourcePosition() { }

	public byte get_uDiffractionEmitterSide() { }

	public byte get_uDiffractionListenerSide() { }

	internal static IntPtr getCPtr(AkImageSourceParams obj) { }

	public void set_fDiffraction(float value) { }

	public void set_fDistanceScalingFactor(float value) { }

	public void set_fLevel(float value) { }

	public void set_fOcclusion(float value) { }

	public void set_sourcePosition(AkVector64 value) { }

	public void set_uDiffractionEmitterSide(byte value) { }

	public void set_uDiffractionListenerSide(byte value) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

