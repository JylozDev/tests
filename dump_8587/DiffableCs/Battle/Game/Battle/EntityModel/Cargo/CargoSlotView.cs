namespace Game.Battle.EntityModel.Cargo;

public class CargoSlotView : MonoBehaviour, IRoomCulledView
{
	[CompilerGenerated]
	[SerializeField]
	private TargetObjectView <TargetObjectView>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Transform <Container>k__BackingField; //Field offset: 0x28

	public private Transform Container
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TargetObjectView TargetObjectView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CargoSlotView() { }

	[CompilerGenerated]
	public Transform get_Container() { }

	[CompilerGenerated]
	public TargetObjectView get_TargetObjectView() { }

	private void OnDrawGizmos() { }

	public ITargetObject RegisterCargoAndGetTargetObject(CargoView cargo, int entityId) { }

	[CompilerGenerated]
	private void set_Container(Transform value) { }

	[CompilerGenerated]
	private void set_TargetObjectView(TargetObjectView value) { }

	public override void SetRoomCulled(bool value) { }

	public void UnregisterCargo() { }

}

