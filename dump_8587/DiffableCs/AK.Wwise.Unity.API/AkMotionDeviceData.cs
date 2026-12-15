//Type is in global namespace

public class AkMotionDeviceData : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public AkMotionDeviceType deviceType
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public AkMotionInputProfile inputProfile
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	internal AkMotionDeviceData(IntPtr cPtr, bool cMemoryOwn) { }

	public AkMotionDeviceData() { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public AkMotionDeviceType get_deviceType() { }

	public AkMotionInputProfile get_inputProfile() { }

	internal static IntPtr getCPtr(AkMotionDeviceData obj) { }

	public void set_deviceType(AkMotionDeviceType value) { }

	public void set_inputProfile(AkMotionInputProfile value) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

