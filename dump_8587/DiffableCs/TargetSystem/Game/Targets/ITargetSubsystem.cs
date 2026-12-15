namespace Game.Targets;

public interface ITargetSubsystem
{

	public void Add(ITargetObject targetObject, ITargetProvider targetProvider, string debugId) { }

	public void Remove(ITargetObject targetObject, ITargetProvider targetProvider) { }

}

