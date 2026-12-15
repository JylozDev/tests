namespace Game.Battle.HideObject;

public class HideObjectTargetProvider : TargetProvider
{
	private readonly HideObjectView _view; //Field offset: 0x20
	private readonly UnityRaycastTargetOptions _targetOptions; //Field offset: 0x28
	private readonly HideObjectTargetActions _targetActions; //Field offset: 0x30
	private readonly UnavailableTargetActionsKeys _unavailable; //Field offset: 0x38
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x40

	public HideObjectTargetProvider(HideObjectTargetActions targetActions, BattleScreenContent content, IBattleEntitiesModel battleEntitiesModel) { }

	private LocalizedString GetInvalidNotification() { }

	protected virtual ITargetAction GetTargetAction() { }

}

