namespace Game.Realm.Map.InfoPanel;

public class InfoPanelPartyBonusUpdater : IUpdater
{
	private readonly RealmInfoPanelDialogView _view; //Field offset: 0x10
	private readonly RealmModel _realmModel; //Field offset: 0x18
	private readonly PartyModel _partyModel; //Field offset: 0x20
	private readonly CodexBuffsViewDescriptions _buffsViewDescriptions; //Field offset: 0x28
	private Nullable<Int32> _partySize; //Field offset: 0x30
	private BattlePartyModeDescription _battlePartyMode; //Field offset: 0x38

	public InfoPanelPartyBonusUpdater(RealmInfoPanelDialogView view, RealmModel realmModel, PartyModel partyModel, CodexBuffsViewDescriptions buffsViewDescriptions) { }

	private void SetBuff(PercentBuffView view, CodexBuffsDescription description, float value, ModifierState state) { }

	public override void Update() { }

}

