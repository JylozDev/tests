//Type is in global namespace

public class AkPositioningInfo : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public bool bEnableAttenuation
	{
		 get { } //Length: 178
		 set { } //Length: 187
	}

	public bool bHoldEmitterPosAndOrient
	{
		 get { } //Length: 178
		 set { } //Length: 187
	}

	public bool bUseConeAttenuation
	{
		 get { } //Length: 178
		 set { } //Length: 187
	}

	public Ak3DPositionType e3dPositioningType
	{
		 get { } //Length: 173
		 set { } //Length: 186
	}

	public Ak3DSpatializationMode e3DSpatializationMode
	{
		 get { } //Length: 173
		 set { } //Length: 186
	}

	public float fCenterPct
	{
		 get { } //Length: 173
		 set { } //Length: 189
	}

	public float fConeMaxAttenuation
	{
		 get { } //Length: 173
		 set { } //Length: 189
	}

	public float fInnerAngle
	{
		 get { } //Length: 173
		 set { } //Length: 189
	}

	public float fMaxDistance
	{
		 get { } //Length: 173
		 set { } //Length: 189
	}

	public float fOuterAngle
	{
		 get { } //Length: 173
		 set { } //Length: 189
	}

	public float fVolAuxGameDefAtMaxDist
	{
		 get { } //Length: 173
		 set { } //Length: 189
	}

	public float fVolAuxUserDefAtMaxDist
	{
		 get { } //Length: 173
		 set { } //Length: 189
	}

	public float fVolDryAtMaxDist
	{
		 get { } //Length: 173
		 set { } //Length: 189
	}

	public float HPFCone
	{
		 get { } //Length: 173
		 set { } //Length: 189
	}

	public float HPFValueAtMaxDist
	{
		 get { } //Length: 173
		 set { } //Length: 189
	}

	public float LPFCone
	{
		 get { } //Length: 173
		 set { } //Length: 189
	}

	public float LPFValueAtMaxDist
	{
		 get { } //Length: 173
		 set { } //Length: 189
	}

	public AkSpeakerPanningType pannerType
	{
		 get { } //Length: 173
		 set { } //Length: 186
	}

	internal AkPositioningInfo(IntPtr cPtr, bool cMemoryOwn) { }

	public AkPositioningInfo() { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public bool get_bEnableAttenuation() { }

	public bool get_bHoldEmitterPosAndOrient() { }

	public bool get_bUseConeAttenuation() { }

	public Ak3DPositionType get_e3dPositioningType() { }

	public Ak3DSpatializationMode get_e3DSpatializationMode() { }

	public float get_fCenterPct() { }

	public float get_fConeMaxAttenuation() { }

	public float get_fInnerAngle() { }

	public float get_fMaxDistance() { }

	public float get_fOuterAngle() { }

	public float get_fVolAuxGameDefAtMaxDist() { }

	public float get_fVolAuxUserDefAtMaxDist() { }

	public float get_fVolDryAtMaxDist() { }

	public float get_HPFCone() { }

	public float get_HPFValueAtMaxDist() { }

	public float get_LPFCone() { }

	public float get_LPFValueAtMaxDist() { }

	public AkSpeakerPanningType get_pannerType() { }

	internal static IntPtr getCPtr(AkPositioningInfo obj) { }

	public void set_bEnableAttenuation(bool value) { }

	public void set_bHoldEmitterPosAndOrient(bool value) { }

	public void set_bUseConeAttenuation(bool value) { }

	public void set_e3dPositioningType(Ak3DPositionType value) { }

	public void set_e3DSpatializationMode(Ak3DSpatializationMode value) { }

	public void set_fCenterPct(float value) { }

	public void set_fConeMaxAttenuation(float value) { }

	public void set_fInnerAngle(float value) { }

	public void set_fMaxDistance(float value) { }

	public void set_fOuterAngle(float value) { }

	public void set_fVolAuxGameDefAtMaxDist(float value) { }

	public void set_fVolAuxUserDefAtMaxDist(float value) { }

	public void set_fVolDryAtMaxDist(float value) { }

	public void set_HPFCone(float value) { }

	public void set_HPFValueAtMaxDist(float value) { }

	public void set_LPFCone(float value) { }

	public void set_LPFValueAtMaxDist(float value) { }

	public void set_pannerType(AkSpeakerPanningType value) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

