namespace Game.Battle.Entities.Building;

public class CumulativeChargerTargetProvider : TargetProvider
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public CumulativeItemDescription targetCumulativeItem; //Field offset: 0x10

		public <>c__DisplayClass7_0() { }

		internal bool <HasTargetCumulativeInventoryItem>b__0(InventoryItemDescription description) { }

	}

	private readonly CumulativeChargerTargetActions _targetActions; //Field offset: 0x20
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x28
	private readonly CumulativeChargerModel _model; //Field offset: 0x30
	private readonly UnavailableTargetActionsKeys _unavailableKeys; //Field offset: 0x38
	private readonly NotificationError _notificationError; //Field offset: 0x40
	private readonly List<Object> _arguments; //Field offset: 0x48

	public CumulativeChargerTargetProvider(CumulativeChargerTargetActions targetActions, IBattleEntitiesModel battleEntitiesModel, CumulativeChargerModel model, UnavailableTargetActionsKeys unavailableKeys, NotificationError notificationError) { }

	protected virtual ITargetAction GetTargetAction() { }

	private bool HasTargetCumulativeInventoryItem() { }

}

