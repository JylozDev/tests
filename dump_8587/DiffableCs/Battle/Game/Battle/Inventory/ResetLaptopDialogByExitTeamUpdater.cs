namespace Game.Battle.Inventory;

public class ResetLaptopDialogByExitTeamUpdater : IUpdater
{
	private readonly IPartyMemberAccessModel _partyMemberAccessModel; //Field offset: 0x10
	private readonly IScreenModel _screenModel; //Field offset: 0x18
	private readonly long _characterPublicId; //Field offset: 0x20
	private readonly long _traderPublicId; //Field offset: 0x28

	public ResetLaptopDialogByExitTeamUpdater(IPartyMemberAccessModel partyMemberAccessModel, long characterPublicId, LaptopDialogModel laptopDialogModel, long traderPublicId) { }

	public override void Update() { }

}

