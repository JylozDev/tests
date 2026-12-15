namespace Game.Global;

public class MaterialInstanceWrapper : ISharedMaterialsProvider
{
	[CompilerGenerated]
	[SerializeField]
	private MaterialInstanceProvider <MaterialInstanceProvider>k__BackingField; //Field offset: 0x10

	public override event Action MaterialsUpdated
	{
		 add { } //Length: 30
		 remove { } //Length: 30
	}

	public private MaterialInstanceProvider MaterialInstanceProvider
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public MaterialInstanceWrapper() { }

	public override void add_MaterialsUpdated(Action value) { }

	[CompilerGenerated]
	public MaterialInstanceProvider get_MaterialInstanceProvider() { }

	public override List<Material> GetMaterials() { }

	public override void remove_MaterialsUpdated(Action value) { }

	[CompilerGenerated]
	private void set_MaterialInstanceProvider(MaterialInstanceProvider value) { }

}

