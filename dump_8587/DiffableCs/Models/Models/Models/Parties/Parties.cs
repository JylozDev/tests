namespace Models.Models.Parties;

public class Parties : IParties
{
	private readonly Dictionary<String, PartyModel> _parties; //Field offset: 0x10
	private readonly Dictionary<Int32, PartyModel> _partiesByEntity; //Field offset: 0x18

	public override ValueCollection<String, PartyModel> Values
	{
		 get { } //Length: 68
	}

	public Parties() { }

	public override void AddParty(PartyModel partyModel) { }

	public override void AddToParty(int entityId, string partyId) { }

	public override ValueCollection<String, PartyModel> get_Values() { }

	public override void RemoveFromParty(int entityId) { }

	public override void RemoveParty(string partyId) { }

	public override bool TryGetParty(string partyId, out PartyModel partyModel) { }

	public override bool TryGetPartyByEntity(int entityId, out PartyModel partyModel) { }

}

