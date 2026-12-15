//Type is in global namespace

public class AkResourceMonitorDataSummary : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public uint nbActiveEvents
	{
		 get { } //Length: 173
		 set { } //Length: 186
	}

	public uint physicalVoices
	{
		 get { } //Length: 173
		 set { } //Length: 186
	}

	public float pluginCPU
	{
		 get { } //Length: 173
		 set { } //Length: 189
	}

	public float totalCPU
	{
		 get { } //Length: 173
		 set { } //Length: 189
	}

	public uint totalVoices
	{
		 get { } //Length: 173
		 set { } //Length: 186
	}

	public uint virtualVoices
	{
		 get { } //Length: 173
		 set { } //Length: 186
	}

	internal AkResourceMonitorDataSummary(IntPtr cPtr, bool cMemoryOwn) { }

	public AkResourceMonitorDataSummary() { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public uint get_nbActiveEvents() { }

	public uint get_physicalVoices() { }

	public float get_pluginCPU() { }

	public float get_totalCPU() { }

	public uint get_totalVoices() { }

	public uint get_virtualVoices() { }

	internal static IntPtr getCPtr(AkResourceMonitorDataSummary obj) { }

	public void set_nbActiveEvents(uint value) { }

	public void set_physicalVoices(uint value) { }

	public void set_pluginCPU(float value) { }

	public void set_totalCPU(float value) { }

	public void set_totalVoices(uint value) { }

	public void set_virtualVoices(uint value) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

