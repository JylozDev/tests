namespace Game.Battle.Entities.BuyerEntity;

public class BuyerTargetProvider : TargetProvider
{
	private readonly BuyerTargetActions _buyerTargetActions; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x30
	private readonly TutorialModel _tutorialModel; //Field offset: 0x38
	private readonly SectorDescription _locationSector; //Field offset: 0x40

	public BuyerTargetProvider(BuyerTargetActions buyerTargetActions, IBattleEntitiesModel battleEntitiesModel, UnavailableTargetActionsKeys unavailableKeys, TutorialModel tutorialModel, SectorDescription locationSector) { }

	protected virtual ITargetAction GetTargetAction() { }

}

