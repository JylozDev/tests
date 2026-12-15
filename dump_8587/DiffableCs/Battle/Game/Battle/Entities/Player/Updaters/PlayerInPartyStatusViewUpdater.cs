namespace Game.Battle.Entities.Player.Updaters;

public class PlayerInPartyStatusViewUpdater : IUpdater
{
	private readonly KeyboardMemberPanelView _uiView; //Field offset: 0x10
	private readonly PartyModel _partyModel; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20
	private bool _isInParty; //Field offset: 0x28

	public PlayerInPartyStatusViewUpdater(KeyboardMemberPanelView uiView, PartyModel partyModel, INow now) { }

	private void SetSinglePlayer() { }

	public override void Update() { }

	private void UpdateCheckStatus() { }

	private void UpdateColor() { }

	private void UpdateLeader() { }

}

