namespace UnityEngine.Rendering.UnifiedRayTracing;

public class UnifiedRayTracingException : Exception
{
	[CompilerGenerated]
	private UnifiedRayTracingError <errorCode>k__BackingField; //Field offset: 0x90

	public private UnifiedRayTracingError errorCode
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public UnifiedRayTracingException(string message, UnifiedRayTracingError errorCode) { }

	[CompilerGenerated]
	public UnifiedRayTracingError get_errorCode() { }

	[CompilerGenerated]
	private void set_errorCode(UnifiedRayTracingError value) { }

}

