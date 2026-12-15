namespace Game.Global.Party;

public class PartyMemberLayerInfoPanelViewUpdater : IUpdater
{
	private readonly PartyMemberModel _memberModel; //Field offset: 0x10
	private readonly PartyModel _partyModel; //Field offset: 0x18
	private readonly PartyMemberPanelView _uiView; //Field offset: 0x20
	private readonly CodexBuffsViewDescriptions _buffsViewDescriptions; //Field offset: 0x28
	private readonly INow _now; //Field offset: 0x30
	private readonly PercentBuffView _buffView; //Field offset: 0x38
	private CodexBuffsDescription _activeStatus; //Field offset: 0x40
	private bool _isCriticalHealth; //Field offset: 0x48
	private bool _isInstantlyChangeHp; //Field offset: 0x49
	private int _oldArmorSegments; //Field offset: 0x4C
	private int _oldHp; //Field offset: 0x50
	private int _oldArmorAmount; //Field offset: 0x54
	private HealthState _healthState; //Field offset: 0x58

	public PartyMemberLayerInfoPanelViewUpdater(PartyMemberModel memberModel, PartyMemberPanelView uiView, PartyModel partyModel, CodexBuffsViewDescriptions buffsViewDescriptions, INow now) { }

	private void DisableHpArmor() { }

	private float GetHealthRatio(int health, IMemberBattleDataModel characterInfo, int maxHealth) { }

	private void HideProgress() { }

	private void SetProgress(long duration, long endTs, bool isIncrease, ProgressState state) { }

	public override void Update() { }

	private void UpdateArmor(int armorAmount, InventoryItemDescription armorItem, PlayerRoleDescription playerRoleDescription) { }

	private void UpdateHealth(IMemberBattleDataModel characterInfo, int health, BattleCharacterConfig battleCharacterConfig) { }

	private void UpdateHpArmor() { }

	private void UpdateHpArmorByCharacter(IMemberBattleDataModel characterInfo) { }

	private void UpdateStateIcon(CodexBuffsDescription activeStatus) { }

	private void UpdateStatus() { }

}

