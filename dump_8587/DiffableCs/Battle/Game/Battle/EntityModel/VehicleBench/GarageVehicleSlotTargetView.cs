namespace Game.Battle.EntityModel.VehicleBench;

public class GarageVehicleSlotTargetView : MonoBehaviour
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

	public GarageVehicleSlotTargetView() { }

	[CompilerGenerated]
	public Transform get_Container() { }

	[CompilerGenerated]
	public TargetObjectView get_TargetObjectView() { }

	public ITargetObject RegisterAndGetTargetObject(Collider collider, Transform hintPosition, int entityId) { }

	public ITargetObject RegisterAndGetTargetObject(Collider collider, TargetObjectView hintSource, int entityId) { }

	[CompilerGenerated]
	private void set_Container(Transform value) { }

	[CompilerGenerated]
	private void set_TargetObjectView(TargetObjectView value) { }

	public void Unregister() { }

}

