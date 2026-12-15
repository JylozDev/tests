namespace Game.Battle.Target.Debug;

public class TargetSystemDebugRendererUpdater : IUpdater
{
	private const float InteractAreaGameLabelDistance = 1,5; //Field offset: 0x0
	private readonly BattleScreenView _battleScreenView; //Field offset: 0x10
	private readonly TargetSubsystemsResultModel _resultModel; //Field offset: 0x18
	private readonly PreferredTargetModel _preferredTargetModel; //Field offset: 0x20
	private readonly StringBuilder _stringBuilder; //Field offset: 0x28
	private readonly TargetSystemDebugRendererLabelDrawer _labelDrawer; //Field offset: 0x30
	private readonly TargetSystemDebugRendererGizmosDrawer _gizmosDrawer; //Field offset: 0x38

	public TargetSystemDebugRendererUpdater(BattleModel battleModel, BattleScreenView battleScreenView, InteractRaycastModel interactRaycastModel, IRegisterDisposable registerDisposable) { }

	public override void Update() { }

}

