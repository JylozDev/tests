namespace IK;

public class IKUpdateLoop
{
	[CompilerGenerated]
	private static Action Update; //Field offset: 0x0
	private static readonly ProfilerMarker _profilerMarker; //Field offset: 0x8

	public static event Action Update
	{
		[CompilerGenerated]
		 add { } //Length: 238
		[CompilerGenerated]
		 remove { } //Length: 238
	}

	private static IKUpdateLoop() { }

	public IKUpdateLoop() { }

	[CompilerGenerated]
	public static void add_Update(Action value) { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	private static void DiscardCallbacks() { }

	private static bool InsertBefore(ref PlayerLoopSystem system, PlayerLoopSystem newSystem) { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::AfterAssembliesLoaded (2))]
	private static void Install() { }

	[CompilerGenerated]
	public static void remove_Update(Action value) { }

	private static void RemoveSystem(ref PlayerLoopSystem system) { }

	private static void Run() { }

}

