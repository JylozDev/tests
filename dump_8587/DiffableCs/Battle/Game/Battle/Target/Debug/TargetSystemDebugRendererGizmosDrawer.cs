namespace Game.Battle.Target.Debug;

public class TargetSystemDebugRendererGizmosDrawer
{
	private readonly BattleCameraModel _cameraModel; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly InteractRaycastModel _interactRaycastModel; //Field offset: 0x20
	private readonly INow _now; //Field offset: 0x28
	private readonly Dictionary<Byte, Color> _defaultSurfaceTypesColors; //Field offset: 0x30

	public TargetSystemDebugRendererGizmosDrawer(BattleCameraModel cameraModel, IBattleEntitiesModel battleEntitiesModel, InteractRaycastModel interactRaycastModel, INow now) { }

}

