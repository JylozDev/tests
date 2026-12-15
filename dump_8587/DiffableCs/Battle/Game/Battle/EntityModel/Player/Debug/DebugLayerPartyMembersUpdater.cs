namespace Game.Battle.EntityModel.Player.Debug;

public class DebugLayerPartyMembersUpdater : IUpdater
{
	private readonly BattlePartyMembersData _data; //Field offset: 0x10
	private readonly DebugLayerPartyMembersView _view; //Field offset: 0x18

	public DebugLayerPartyMembersUpdater(GameObject parent, BattlePartyMembersData data) { }

	public override void Update() { }

}

