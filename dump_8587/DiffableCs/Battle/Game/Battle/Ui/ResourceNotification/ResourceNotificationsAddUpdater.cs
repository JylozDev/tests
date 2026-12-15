namespace Game.Battle.Ui.ResourceNotification;

public class ResourceNotificationsAddUpdater : IUpdater
{
	private readonly ResourceNotificationsViewModel _viewsModel; //Field offset: 0x10
	private readonly ResourceNotificationModel _resourceNotificationModel; //Field offset: 0x18
	private readonly BattleUISoundModel _soundModel; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private readonly IComponentInstantiateContent<ResourceNotificationView> _viewContent; //Field offset: 0x30
	private readonly Transform _container; //Field offset: 0x38
	private readonly ResourceNotificationViewDescription _viewDescription; //Field offset: 0x40
	private readonly InventoryItemTypeViewDescriptions _inventoryItemTypeViewDescriptions; //Field offset: 0x48
	private readonly INow _now; //Field offset: 0x50
	private long _waitSpawnEndTs; //Field offset: 0x58

	public ResourceNotificationsAddUpdater(ResourceNotificationsViewModel viewsModel, BattleModel battleModel, IComponentInstantiateContent<ResourceNotificationView> viewContent, Transform container, ResourceNotificationViewDescription viewDescription, GlobalScreenContent globalScreenContent, INow now) { }

	private Vector3 GetNextViewPosition() { }

	public override void Update() { }

}

