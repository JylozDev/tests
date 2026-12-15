namespace Game.Battle;

public class UnlockRequirementItemPositionModel
{
	private readonly Dictionary<InventoryItemDescription, List`1<Vector3>> _unlockRequirementItemEntities; //Field offset: 0x10

	public UnlockRequirementItemPositionModel() { }

	public void Add(InventoryItemDescription item, Vector3 position) { }

	public bool TryGetPosition(InventoryItemDescription item, out Vector3 position) { }

}

