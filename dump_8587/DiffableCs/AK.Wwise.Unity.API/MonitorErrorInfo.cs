//Type is in global namespace

public class MonitorErrorInfo : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public string m_message
	{
		 get { } //Length: 218
		 set { } //Length: 204
	}

	public string m_name
	{
		 get { } //Length: 218
		 set { } //Length: 204
	}

	internal MonitorErrorInfo(IntPtr cPtr, bool cMemoryOwn) { }

	public MonitorErrorInfo(string in_name, string in_message) { }

	public MonitorErrorInfo(string in_name) { }

	public MonitorErrorInfo() { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public string get_m_message() { }

	public string get_m_name() { }

	internal static IntPtr getCPtr(MonitorErrorInfo obj) { }

	public void set_m_message(string value) { }

	public void set_m_name(string value) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

