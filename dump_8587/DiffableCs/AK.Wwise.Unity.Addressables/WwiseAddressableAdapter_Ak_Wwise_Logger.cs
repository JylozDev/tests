//Type is in global namespace

public class WwiseAddressableAdapter_Ak_Wwise_Logger : WwiseAddressableAdapter_Null
{

	public WwiseAddressableAdapter_Ak_Wwise_Logger() { }

	public virtual void ResetInstance(ref AkUnitySoundEngineInitialization instance) { }

	public virtual void WwiseError(string message) { }

	public virtual void WwiseErrorFormat(string message, Object[] args) { }

	public virtual void WwiseLog(string message) { }

	public virtual void WwiseLogFormat(string message, Object[] args) { }

	public virtual void WwiseWarning(string message) { }

	public virtual void WwiseWarningFormat(string message, Object[] args) { }

}

