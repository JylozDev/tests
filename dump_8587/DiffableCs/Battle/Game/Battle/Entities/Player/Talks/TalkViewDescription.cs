namespace Game.Battle.Entities.Player.Talks;

public class TalkViewDescription : IIdentified
{
	public IdentifiedProperty<TalkDescription> Identified; //Field offset: 0x10
	public List<IdentifiedProperty`1<PlayerRoleDescription>> Roles; //Field offset: 0x18
	public TalkGraph Graph; //Field offset: 0x20

	public override string Id
	{
		 get { } //Length: 61
	}

	public TalkViewDescription() { }

	public override string get_Id() { }

	public bool HasRole(string roleId) { }

	public static TalkGraph op_Implicit(TalkViewDescription viewDescription) { }

}

