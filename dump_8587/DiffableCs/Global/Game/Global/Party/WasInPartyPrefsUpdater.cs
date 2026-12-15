namespace Game.Global.Party;

public class WasInPartyPrefsUpdater : IUpdater
{
	private readonly PartyModel _partyModel; //Field offset: 0x10
	private readonly PlayerPrefsModel _playerPrefsModel; //Field offset: 0x18
	private readonly ISerializedModel _playerPrefsSerialized; //Field offset: 0x20

	public WasInPartyPrefsUpdater(PartyModel partyModel, PlayerPrefsModel playerPrefsModel) { }

	public override void Update() { }

}

