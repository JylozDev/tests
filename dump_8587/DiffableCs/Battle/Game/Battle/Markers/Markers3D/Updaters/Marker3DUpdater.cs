namespace Game.Battle.Markers.Markers3D.Updaters;

public abstract class Marker3DUpdater : IUpdater
{

	protected Marker3DUpdater() { }

	public override void Update() { }

	protected abstract void UpdateData() { }

	protected abstract void UpdateVisibility(out bool isActuallyVisible) { }

}

