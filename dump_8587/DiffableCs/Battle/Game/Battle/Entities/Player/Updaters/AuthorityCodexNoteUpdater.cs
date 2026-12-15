namespace Game.Battle.Entities.Player.Updaters;

public class AuthorityCodexNoteUpdater : IUpdater
{
	private readonly RobberAuthorityModel _authority; //Field offset: 0x10
	private readonly ClientCodexModel _codex; //Field offset: 0x18
	private int _points; //Field offset: 0x20

	public AuthorityCodexNoteUpdater(RobberAuthorityModel authority, ClientCodexModel codex) { }

	public override void Update() { }

}

