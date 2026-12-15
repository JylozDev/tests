namespace Game.Realm.Map;

public class RealmLocationPointerUpdater : IUpdater
{
	private readonly RegionUserSettlementModel _settlementModel; //Field offset: 0x10
	private readonly RealmModel _realmModel; //Field offset: 0x18
	private readonly RealmUiView _uiView; //Field offset: 0x20
	private readonly Dictionary<LocationDescription, ButtonView> _locationButtons; //Field offset: 0x28
	private RealmSelection _attentionSelection; //Field offset: 0x30
	private bool _isActive; //Field offset: 0x38

	public RealmLocationPointerUpdater(RegionUserSettlementModel settlementModel, RealmModel realmModel, RealmUiView uiView, IRegisterDisposable disposable) { }

	private void HidePointer() { }

	private void ShowPointer(ButtonView buttonView) { }

	public override void Update() { }

	private void UpdatePointer(RealmSelection attentionSelection) { }

}

