namespace Models.Models.Parties;

public interface IParties
{

	public ValueCollection<String, PartyModel> Values
	{
		 get { } //Length: 0
	}

	public void AddParty(PartyModel partyModel) { }

	public void AddToParty(int entityId, string partyId) { }

	public ValueCollection<String, PartyModel> get_Values() { }

	public void RemoveFromParty(int entityId) { }

	public void RemoveParty(string partyId) { }

	public bool TryGetParty(string partyId, out PartyModel partyModel) { }

	public bool TryGetPartyByEntity(int entityId, out PartyModel partyModel) { }

}

