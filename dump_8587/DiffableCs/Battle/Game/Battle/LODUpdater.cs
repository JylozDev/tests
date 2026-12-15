namespace Game.Battle;

public abstract class LODUpdater
{
	private bool _isStopped; //Field offset: 0x10

	protected LODUpdater() { }

	protected abstract void InnerStart() { }

	protected abstract void InnerStop() { }

	protected abstract void InnerUpdate() { }

	public void Stop() { }

	public override void Update() { }

}

