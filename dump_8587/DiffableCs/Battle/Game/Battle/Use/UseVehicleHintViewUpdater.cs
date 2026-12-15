namespace Game.Battle.Use;

public class UseVehicleHintViewUpdater : IUpdater
{
	private const float _minSqrMagnitude = 0,002; //Field offset: 0x0
	private const float _maxSqrMagnitude = 0,2; //Field offset: 0x0
	private readonly TargetHintViewDescription _platformHintViewDescription; //Field offset: 0x10
	private readonly PreferredTargetModel _preferredTargetModel; //Field offset: 0x18
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x20
	private readonly RectTransform _rectCanvas; //Field offset: 0x28
	private readonly RectTransform _parent; //Field offset: 0x30
	private readonly TargetHintViewDescriptions _targetHintViewDescriptions; //Field offset: 0x38
	private readonly Camera _camera; //Field offset: 0x40
	private readonly INow _now; //Field offset: 0x48
	private readonly IDisposableContent<TargetHintMarkerView> _viewContent; //Field offset: 0x50
	private bool _isActive; //Field offset: 0x58

	public UseVehicleHintViewUpdater(DeviceModel deviceModel, PreferredTargetModel preferredTargetModel, BattleScreenContent battleScreenContent, IBattleEntitiesModel battleEntitiesModel, RectTransform rectCanvas, RectTransform parent, Camera camera, INow now, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__12_0() { }

	private float GetAlpha(Vector3 viewportPosition) { }

	private bool HasIntentionToLeaveVehicle(PlayerEntityModel player) { }

	public override void Update() { }

	private void UpdateView(TargetHintMarkerView view, Vector3 parentNormalizedPosition) { }

}

