namespace Game.Battle.EntityModel.Container;

public class ContainerTargetProvider : TargetProvider
{
	private readonly ContainerEntityModel _entityModel; //Field offset: 0x20
	private readonly ContainerTargetActions _actions; //Field offset: 0x28
	private readonly HintTipKeys _hintTipKeys; //Field offset: 0x30
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x38
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x40
	private readonly LocationEventModel _locationEventModel; //Field offset: 0x48
	private readonly INow _time; //Field offset: 0x50
	private readonly UnityRaycastTargetOptions _targetOptions; //Field offset: 0x58

	public virtual bool IsUnlockContainerProviderCrutch
	{
		 get { } //Length: 3
	}

	public ContainerTargetProvider(ContainerEntityModel entityModel, ContainerTargetActions actions, HintTipKeys hintTipKeys, IBattleEntitiesModel battleEntitiesModel, UnavailableTargetActionsKeys unavailableKeys, LocationEventModel locationEventModel, INow time) { }

	public virtual bool get_IsUnlockContainerProviderCrutch() { }

	protected virtual ITargetAction GetTargetAction() { }

}

