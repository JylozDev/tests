namespace Game.Battle.EntityModel.Cargo;

[RequireComponent(typeof(MaterialInstanceProvider))]
public class CargoHandView : MonoBehaviour, ISharedMaterialsProvider
{
	private static readonly List<Material> _materialInstances; //Field offset: 0x0
	[SerializeField]
	private MaterialInstanceProvider _materialInstanceProvider; //Field offset: 0x20
	[CompilerGenerated]
	private Action MaterialsUpdated; //Field offset: 0x28

	public override event Action MaterialsUpdated
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	private static CargoHandView() { }

	public CargoHandView() { }

	[CompilerGenerated]
	public override void add_MaterialsUpdated(Action value) { }

	private void Awake() { }

	public override List<Material> GetMaterials() { }

	private void OnDestroy() { }

	private void OnMaterialsUpdated() { }

	[CompilerGenerated]
	public override void remove_MaterialsUpdated(Action value) { }

	private void Reset() { }

}

