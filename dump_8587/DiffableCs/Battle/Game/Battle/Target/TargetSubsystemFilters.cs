namespace Game.Battle.Target;

public class TargetSubsystemFilters : TargetSubsystemFilter
{
	private readonly Dictionary<Type, TargetSubsystemFilter> _subsystems; //Field offset: 0x28
	private readonly List<ValueTuple`2<TargetSubsystemFilter, UpdatePolicy>> _filters; //Field offset: 0x30

	public TargetSubsystemFilters() { }

	public virtual void Add(ITargetObject targetObject, ITargetProvider targetProvider, string debugId) { }

	public TargetSubsystemFilters AddSubsystem(TargetSubsystem<T> subsystem, UpdatePolicy updatePolicy) { }

	public void ClearAll() { }

	public virtual void Remove(ITargetObject targetObject, ITargetProvider targetProvider) { }

	protected virtual bool TryFindTarget(out ITargetObject resultTargetObject, out ITargetProvider resultTargetProvider, out float resultDistance) { }

}

