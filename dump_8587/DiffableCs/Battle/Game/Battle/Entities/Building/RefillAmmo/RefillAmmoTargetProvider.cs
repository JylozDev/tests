namespace Game.Battle.Entities.Building.RefillAmmo;

public class RefillAmmoTargetProvider : TargetProvider
{
	private readonly RefillAmmoTargetActions _actions; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x30

	public RefillAmmoTargetProvider(RefillAmmoTargetActions actions, IBattleEntitiesModel battleEntitiesModel, UnavailableTargetActionsKeys unavailableKeys) { }

	protected virtual ITargetAction GetTargetAction() { }

}

