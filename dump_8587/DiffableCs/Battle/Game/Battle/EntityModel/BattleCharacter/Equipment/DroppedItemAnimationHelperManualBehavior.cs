namespace Game.Battle.EntityModel.BattleCharacter.Equipment;

public class DroppedItemAnimationHelperManualBehavior : ManualBehaviour
{
	[SerializeField]
	private Transform _root; //Field offset: 0x20
	[SerializeField]
	private Transform _item; //Field offset: 0x28
	[Range(0, 1)]
	public float Weight; //Field offset: 0x30
	public Vector3 Position; //Field offset: 0x34
	public Quaternion Rotation; //Field offset: 0x40

	public DroppedItemAnimationHelperManualBehavior() { }

	public virtual void ManualUpdate() { }

}

