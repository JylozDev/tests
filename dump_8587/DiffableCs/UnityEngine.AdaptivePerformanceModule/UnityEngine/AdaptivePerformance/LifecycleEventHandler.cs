namespace UnityEngine.AdaptivePerformance;

public sealed class LifecycleEventHandler : MulticastDelegate
{

	public LifecycleEventHandler(object object, IntPtr method) { }

	public override void Invoke(IAdaptivePerformance instance, LifecycleChangeType changeType) { }

}

