namespace Game.Battle.Entities.Grenade.Updaters;

public class GrenadePathViewUpdater : IUpdater
{
	private readonly GrenadePathModel _pathModel; //Field offset: 0x10
	private readonly GrenadePathView _view; //Field offset: 0x18
	private readonly Vector3[] _pathPoints; //Field offset: 0x20

	public GrenadePathViewUpdater(GrenadePathModel pathModel, GrenadeViewDescriptions grenadeViewDescriptions, IRegisterDisposable disposable) { }

	private int CalculatePathPointsCount(int pointsCount, int iterations) { }

	public override void Update() { }

	private void UpdateLineRenderer(Vector3[] lineRendererPoints, int count) { }

}

