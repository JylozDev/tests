//Type is in global namespace

public class AkImageSourceSettings : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public AkImageSourceParams params_
	{
		 get { } //Length: 154
		 set { } //Length: 104
	}

	internal AkImageSourceSettings(IntPtr cPtr, bool cMemoryOwn) { }

	public AkImageSourceSettings() { }

	public AkImageSourceSettings(AkVector64 in_sourcePosition, float in_fDistanceScalingFactor, float in_fLevel) { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public AkImageSourceParams get_params_() { }

	internal static IntPtr getCPtr(AkImageSourceSettings obj) { }

	public void set_params_(AkImageSourceParams value) { }

	internal override void setCPtr(IntPtr cPtr) { }

	public void SetOneTexture(uint in_texture) { }

}

