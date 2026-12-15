namespace Models.Messages;

public class FindRobberyMessage : Message
{
	private readonly IPrimitiveData<LocationDescription> _description; //Field offset: 0x20
	private readonly IPrimitiveData<BattlePartyModeDescription> _battlePartyMode; //Field offset: 0x28

	public BattlePartyModeDescription BattlePartyMode
	{
		 get { } //Length: 70
	}

	public LocationDescription Description
	{
		 get { } //Length: 70
	}

	public virtual string Type
	{
		 get { } //Length: 44
	}

	public FindRobberyMessage(LocationDescription description, BattlePartyModeDescription battlePartyMode) { }

	public FindRobberyMessage() { }

	public BattlePartyModeDescription get_BattlePartyMode() { }

	public LocationDescription get_Description() { }

	public virtual string get_Type() { }

}

