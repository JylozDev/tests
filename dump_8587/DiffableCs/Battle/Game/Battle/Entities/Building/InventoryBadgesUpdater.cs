namespace Game.Battle.Entities.Building;

public class InventoryBadgesUpdater : IUpdater
{
	private readonly BackupInventoryPoliceBadgesModel _backupInventoryPoliceBadges; //Field offset: 0x10
	private readonly PoliceBadgeRepositoryAmountsModel _policeBadgeRepositoryAmounts; //Field offset: 0x18
	private readonly IInventoryModel _inventoryModel; //Field offset: 0x20
	private readonly IPrimitiveModel<PlayerRoleDescription> _role; //Field offset: 0x28
	private readonly InventoryBadgesModel _inventoryBadgesModel; //Field offset: 0x30

	public InventoryBadgesUpdater(InventoryBadgesModel inventoryBadgesModel, BackupInventoryPoliceBadgesModel backupInventoryPoliceBadges, PoliceBadgeRepositoryAmountsModel policeBadgeRepositoryAmounts, IInventoryModel inventoryModel, IPrimitiveModel<PlayerRoleDescription> role) { }

	public override void Update() { }

}

