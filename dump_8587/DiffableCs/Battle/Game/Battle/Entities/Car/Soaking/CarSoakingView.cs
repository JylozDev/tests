namespace Game.Battle.Entities.Car.Soaking;

public class CarSoakingView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private CarMaterialView <CarMaterialView>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private float <WetMapVoxelSize>k__BackingField; //Field offset: 0x28
	[Range(0, 1)]
	[SerializeField]
	private float _dryingSpeed; //Field offset: 0x2C
	[Range(0, 1)]
	[SerializeField]
	private float _dryingSpeedMinimal; //Field offset: 0x30
	[Range(-1, 1)]
	[SerializeField]
	[Tooltip("Чтобы линия намокания не выглядела заметно по воксельному, нужно чтобы сразу несколько вокселей постепенно намокали при пересечении воды, не делайте SoakingStartOffsetY меньше 2 * WetMapVoxelSize.")]
	private float _soakingStartOffsetY; //Field offset: 0x34
	[Range(-1, 1)]
	[SerializeField]
	private float _soakingCompleteOffsetY; //Field offset: 0x38
	[SerializeField]
	private bool _debugSoakingUsingGizmos; //Field offset: 0x3C
	private CarSoakingMechanic _carSoakingMechanic; //Field offset: 0x40

	public private CarMaterialView CarMaterialView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private float WetMapVoxelSize
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public CarSoakingView() { }

	public void ClearSoaking() { }

	[CompilerGenerated]
	public CarMaterialView get_CarMaterialView() { }

	[CompilerGenerated]
	public float get_WetMapVoxelSize() { }

	public void Initialize(CarSoakingModel model, WorldWaterZonesClientModel waterZonesModel, bool locationHasWaterZones) { }

	private void LateUpdate() { }

	private void OnDestroy() { }

	private void OnDrawGizmos() { }

	[CompilerGenerated]
	private void set_CarMaterialView(CarMaterialView value) { }

	[CompilerGenerated]
	private void set_WetMapVoxelSize(float value) { }

	private void Update() { }

}

