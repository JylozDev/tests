namespace Game.Battle.EntityModel.AccessEntity;

public class AccessEntityNotificationUpdater : IUpdater
{
	private readonly AccessEntityModel _accessEntityModel; //Field offset: 0x10
	private readonly BattleModel _battleModel; //Field offset: 0x18
	private readonly GrandHeistViewDescriptions _grandHeistViewDescriptions; //Field offset: 0x20
	private readonly GlobalNotificationModel _globalNotificationModel; //Field offset: 0x28
	private bool _wasChecked; //Field offset: 0x30

	public AccessEntityNotificationUpdater(AccessEntityModel accessEntityModel, GlobalNotificationModel globalNotificationModel, BattleModel battleModel, GrandHeistViewDescriptions grandHeistViewDescriptions) { }

	public override void Update() { }

}

