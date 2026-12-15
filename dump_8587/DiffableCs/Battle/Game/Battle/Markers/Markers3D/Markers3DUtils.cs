namespace Game.Battle.Markers.Markers3D;

public static class Markers3DUtils
{
	private const float _alphaAnimationSpeed = 1,5; //Field offset: 0x0

	public static bool IsHovered(BattleCameraModel cameraModel, TargetColliderComponent targetCollider) { }

	public static bool IsInVisibleDistance(BattleCharacterModel serverPlayer, PositionComponent position, Marker3DViewDescription viewDescription) { }

	public static bool IsInVisibleDistance(BattleCharacterModel serverPlayer, PositionComponent position, float distanceSqr) { }

	public static void UpdateAlpha(bool isVisible, MarkerAlphaView alphaView) { }

	public static void UpdateProgressSteps(INow now, ProgressStepsComponent progress, MarkerProgressView progressView, MarkerTextView progressTextView) { }

	public static void UpdateTimer(INow now, TimerComponent timer, MarkerTimerView timerView) { }

	public static void UpdateTransform(BattleCameraModel cameraModel, PositionComponent position, MarkerTransformView transformView, Marker3DViewDescription viewDescription) { }

}

