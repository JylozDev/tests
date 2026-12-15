namespace Game.Targets;

public abstract class TargetSubsystem : TargetSubsystemFilter
{
	private readonly TargetModel[] _targetModels; //Field offset: 0x0
	private readonly Dictionary<TTargetObject, ITargetProvider> _providersByObjects; //Field offset: 0x0

	protected TargetSubsystem`1(TargetModel[] targetModels) { }

	public virtual void Add(ITargetObject targetObject, ITargetProvider targetProvider, string debugId) { }

	public void Add(TTargetObject targetObject, ITargetProvider targetProvider, string debugId) { }

	protected abstract void OnAdd(TTargetObject targetObject) { }

	protected abstract void OnAddProvider(ITargetProvider targetProvider, string debugId) { }

	protected abstract void OnRemove(TTargetObject targetObject) { }

	protected abstract void OnRemoveProvider(ITargetProvider targetProvider) { }

	public virtual void Remove(ITargetObject targetObject, ITargetProvider targetProvider) { }

	public void Remove(TTargetObject targetObject, ITargetProvider targetProvider) { }

	private void RemoveTargetObject(TTargetObject targetObject) { }

	protected bool TryGet(TTargetObject targetObject, out ITargetProvider targetProvider) { }

}

