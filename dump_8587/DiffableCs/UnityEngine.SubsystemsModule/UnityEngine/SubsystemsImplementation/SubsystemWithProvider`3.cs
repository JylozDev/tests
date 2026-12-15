namespace UnityEngine.SubsystemsImplementation;

public abstract class SubsystemWithProvider : SubsystemWithProvider
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private TSubsystemDescriptor <subsystemDescriptor>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private TProvider <provider>k__BackingField; //Field offset: 0x0

	protected private TProvider provider
	{
		[CompilerGenerated]
		private get { } //Length: 5
	}

	protected SubsystemWithProvider`3() { }

	[CompilerGenerated]
	protected private TProvider get_provider() { }

	protected virtual void OnDestroy() { }

	protected virtual void OnStop() { }

}

