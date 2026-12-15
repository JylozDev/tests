namespace Game.Battle.EntityModel.FirstAidCabinet;

public class FirstAidCabinetTargetProvider : TargetProvider
{
	private readonly FirstAidCabinetTargetActions _actions; //Field offset: 0x20
	private readonly BattleModel _battleModel; //Field offset: 0x28
	private readonly UnavailableTargetActionsKeys _unavailable; //Field offset: 0x30
	private readonly int _modelEntityId; //Field offset: 0x38

	public FirstAidCabinetTargetProvider(FirstAidCabinetTargetActions actions, FirstAidCabinetModel firstAidCabinetModel, BattleModel battleModel, UnavailableTargetActionsKeys unavailable) { }

	protected virtual ITargetAction GetTargetAction() { }

}

