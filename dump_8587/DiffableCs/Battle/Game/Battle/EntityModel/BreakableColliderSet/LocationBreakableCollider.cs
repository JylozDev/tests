namespace Game.Battle.EntityModel.BreakableColliderSet;

public class LocationBreakableCollider
{
	[SerializeField]
	public BreakableColliderView View; //Field offset: 0x10
	[SerializeField]
	public int BodyId; //Field offset: 0x18
	[SerializeField]
	public int AutoLootEntityId; //Field offset: 0x1C

	public LocationBreakableCollider() { }

}

