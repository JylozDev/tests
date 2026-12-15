namespace Game.Battle.Achievement;

public class AchievementsBoardMapUpdater : IUpdater
{
	private static readonly Vector2 _boardCenter; //Field offset: 0x0
	private readonly IUpdater[] _updaters; //Field offset: 0x10

	private static AchievementsBoardMapUpdater() { }

	public AchievementsBoardMapUpdater(AchievementsDialogModel dialogModel, MapViewDescription zoomViewDescription, MapView mapView) { }

	private static float GetCoverZoom(MapView mapView) { }

	public override void Update() { }

}

