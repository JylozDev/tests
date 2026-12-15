//Type is in global namespace

public class AkInitSettings : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public bool bDebugOutOfRangeCheckEnabled
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public bool bEnableGameSyncPreparation
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public bool bOfflineRendering
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public bool bUseLEngineThread
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public bool bUseSoundBankMgrThread
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public AkFloorPlane eFloorPlane
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public float fDebugOutOfRangeLimit
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public float fGameUnitsToMeters
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public float fStreamingLookAheadRatio
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public AkOutputSettings settingsMainOutput
	{
		 get { } //Length: 154
		 set { } //Length: 104
	}

	public string szPluginDLLPath
	{
		 get { } //Length: 123
		 set { } //Length: 93
	}

	public uint uBankReadBufferSize
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public uint uCommandQueueSize
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public uint uContinuousPlaybackLookAhead
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public uint uCpuMonitorQueueMaxSize
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public uint uMaxHardwareTimeoutMs
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public uint uMaxNumPaths
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public uint uMonitorQueuePoolSize
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public uint uNumSamplesPerFrame
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	internal AkInitSettings(IntPtr cPtr, bool cMemoryOwn) { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public bool get_bDebugOutOfRangeCheckEnabled() { }

	public bool get_bEnableGameSyncPreparation() { }

	public bool get_bOfflineRendering() { }

	public bool get_bUseLEngineThread() { }

	public bool get_bUseSoundBankMgrThread() { }

	public AkFloorPlane get_eFloorPlane() { }

	public float get_fDebugOutOfRangeLimit() { }

	public float get_fGameUnitsToMeters() { }

	public float get_fStreamingLookAheadRatio() { }

	public AkOutputSettings get_settingsMainOutput() { }

	public string get_szPluginDLLPath() { }

	public uint get_uBankReadBufferSize() { }

	public uint get_uCommandQueueSize() { }

	public uint get_uContinuousPlaybackLookAhead() { }

	public uint get_uCpuMonitorQueueMaxSize() { }

	public uint get_uMaxHardwareTimeoutMs() { }

	public uint get_uMaxNumPaths() { }

	public uint get_uMonitorQueuePoolSize() { }

	public uint get_uNumSamplesPerFrame() { }

	internal static IntPtr getCPtr(AkInitSettings obj) { }

	public void set_bDebugOutOfRangeCheckEnabled(bool value) { }

	public void set_bEnableGameSyncPreparation(bool value) { }

	public void set_bOfflineRendering(bool value) { }

	public void set_bUseLEngineThread(bool value) { }

	public void set_bUseSoundBankMgrThread(bool value) { }

	public void set_eFloorPlane(AkFloorPlane value) { }

	public void set_fDebugOutOfRangeLimit(float value) { }

	public void set_fGameUnitsToMeters(float value) { }

	public void set_fStreamingLookAheadRatio(float value) { }

	public void set_settingsMainOutput(AkOutputSettings value) { }

	public void set_szPluginDLLPath(string value) { }

	public void set_uBankReadBufferSize(uint value) { }

	public void set_uCommandQueueSize(uint value) { }

	public void set_uContinuousPlaybackLookAhead(uint value) { }

	public void set_uCpuMonitorQueueMaxSize(uint value) { }

	public void set_uMaxHardwareTimeoutMs(uint value) { }

	public void set_uMaxNumPaths(uint value) { }

	public void set_uMonitorQueuePoolSize(uint value) { }

	public void set_uNumSamplesPerFrame(uint value) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

