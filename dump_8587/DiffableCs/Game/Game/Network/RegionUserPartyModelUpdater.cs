namespace Game.Network;

public class RegionUserPartyModelUpdater : IUpdater
{
	private readonly PartyModel _partyModel; //Field offset: 0x10
	private readonly PublicIdModel _publicIdModel; //Field offset: 0x18

	public RegionUserPartyModelUpdater(PartyModel partyModel, PublicIdModel publicIdModel) { }

	public override void Update() { }

}

