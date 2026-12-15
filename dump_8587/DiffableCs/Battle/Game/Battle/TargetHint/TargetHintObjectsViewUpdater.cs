namespace Game.Battle.TargetHint;

public class TargetHintObjectsViewUpdater : IUpdater
{
	private readonly TargetHintObjectsModel _targetHintObjectsModel; //Field offset: 0x10
	private readonly RectTransform _rectCanvas; //Field offset: 0x18
	private readonly RectTransform _parent; //Field offset: 0x20
	private readonly PooledLoadedComponentContent<TargetHintMarkerView> _template; //Field offset: 0x28
	private readonly TargetHintViewDescription _platformHintViewDescription; //Field offset: 0x30
	private readonly Dictionary<ITargetObject, IDisposableContent`1<TargetHintMarkerView>> _viewContents; //Field offset: 0x38

	public TargetHintObjectsViewUpdater(TargetHintObjectsModel targetHintObjectsModel, DeviceModel deviceModel, BattleScreenContent battleScreenContent, RectTransform rectCanvas, RectTransform parent, IRegisterDisposable registerDisposable) { }

	[CompilerGenerated]
	private void <.ctor>b__6_0() { }

	private void CreateHints() { }

	private void RemoveHints() { }

	public override void Update() { }

	private void UpdateView() { }

}

