namespace UnityEngine.AdaptivePerformance.Basic;

internal class BasicAdaptivePerformanceSubsystem : AdaptivePerformanceSubsystem
{
	public class BasicProvider : APProvider, IApplicationLifecycle, IDevicePerformanceLevelControl
	{
		private PerformanceDataRecord m_UpdatedPerfRecord; //Field offset: 0x20
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		private bool <Initialized>k__BackingField; //Field offset: 0x5C
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		private Feature <Capabilities>k__BackingField; //Field offset: 0x60

		public virtual IApplicationLifecycle ApplicationLifecycle
		{
			 get { } //Length: 4
		}

		public virtual Feature Capabilities
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public virtual bool Initialized
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public override int MaxCpuPerformanceLevel
		{
			 get { } //Length: 8
		}

		public override int MaxGpuPerformanceLevel
		{
			 get { } //Length: 8
		}

		public virtual IDevicePerformanceLevelControl PerformanceLevelControl
		{
			 get { } //Length: 4
		}

		public virtual string Stats
		{
			 get { } //Length: 44
		}

		public virtual Version Version
		{
			 get { } //Length: 86
		}

		public BasicProvider() { }

		public override void ApplicationPause() { }

		public override void ApplicationResume() { }

		public virtual void Destroy() { }

		public override bool EnableCpuBoost() { }

		public override bool EnableGpuBoost() { }

		public virtual IApplicationLifecycle get_ApplicationLifecycle() { }

		[CompilerGenerated]
		public virtual Feature get_Capabilities() { }

		[CompilerGenerated]
		public virtual bool get_Initialized() { }

		public override int get_MaxCpuPerformanceLevel() { }

		public override int get_MaxGpuPerformanceLevel() { }

		public virtual IDevicePerformanceLevelControl get_PerformanceLevelControl() { }

		public virtual string get_Stats() { }

		public virtual Version get_Version() { }

		[CompilerGenerated]
		public virtual void set_Capabilities(Feature value) { }

		[CompilerGenerated]
		public virtual void set_Initialized(bool value) { }

		public override bool SetPerformanceLevel(ref int cpuLevel, ref int gpuLevel) { }

		public virtual void Stop() { }

		public virtual PerformanceDataRecord Update() { }

	}


	public BasicAdaptivePerformanceSubsystem() { }

}

