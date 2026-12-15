//Type is in global namespace

public class AkDeviceDescription : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public string deviceName
	{
		 get { } //Length: 123
		 set { } //Length: 93
	}

	public AkAudioDeviceState deviceStateMask
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public uint idDevice
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public bool isDefaultDevice
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	internal AkDeviceDescription(IntPtr cPtr, bool cMemoryOwn) { }

	public AkDeviceDescription() { }

	public void Clear() { }

	public void Clone(AkDeviceDescription other) { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public string get_deviceName() { }

	public AkAudioDeviceState get_deviceStateMask() { }

	public uint get_idDevice() { }

	public bool get_isDefaultDevice() { }

	internal static IntPtr getCPtr(AkDeviceDescription obj) { }

	public static int GetSizeOf() { }

	public void set_deviceName(string value) { }

	public void set_deviceStateMask(AkAudioDeviceState value) { }

	public void set_idDevice(uint value) { }

	public void set_isDefaultDevice(bool value) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

