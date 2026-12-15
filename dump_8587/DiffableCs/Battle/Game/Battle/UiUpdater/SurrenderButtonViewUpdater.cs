namespace Game.Battle.UiUpdater;

public class SurrenderButtonViewUpdater : IUpdater
{
	private readonly SurrenderView _uiView; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20
	private readonly PersonalNotificationModel _personalNotificationModel; //Field offset: 0x28
	private readonly LocalizedString _surrenderLocalizedString; //Field offset: 0x30
	private SurrenderState _state; //Field offset: 0x38

	public SurrenderButtonViewUpdater(SurrenderView uiView, IBattleEntitiesModel battleEntitiesModel, INow now, PersonalNotificationModel personalNotificationModel, LocalizedString surrenderLocalizedString) { }

	public override void Update() { }

}

