namespace Game.Battle.Entities.Car;

public class CarMaterialView : MonoBehaviour, ISharedRendererProvider
{
	internal class RendererGroup
	{
		[CompilerGenerated]
		[SerializeField]
		private Transform <GroupParentTransform>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		[SerializeField]
		private List<Renderer> <RenderersSolid>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		[SerializeField]
		private List<Renderer> <RenderersGlass>k__BackingField; //Field offset: 0x20
		private Material _cachedSolidMaterialInstance; //Field offset: 0x28
		private Material _cachedGlassMaterialInstance; //Field offset: 0x30

		public private Transform GroupParentTransform
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public private List<Renderer> RenderersGlass
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public private List<Renderer> RenderersSolid
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public RendererGroup(Transform groupParentTransform) { }

		[CompilerGenerated]
		public Transform get_GroupParentTransform() { }

		[CompilerGenerated]
		public List<Renderer> get_RenderersGlass() { }

		[CompilerGenerated]
		public List<Renderer> get_RenderersSolid() { }

		public Material GetGlassMaterialInstance(MaterialInstanceProvider instanceProvider) { }

		public Material GetSolidMaterialInstance(MaterialInstanceProvider instanceProvider) { }

		private void RefreshMaterialInstance(MaterialInstanceProvider instanceProvider, List<Renderer> renderers, ref Material materialInstance) { }

		[CompilerGenerated]
		private void set_GroupParentTransform(Transform value) { }

		[CompilerGenerated]
		private void set_RenderersGlass(List<Renderer> value) { }

		[CompilerGenerated]
		private void set_RenderersSolid(List<Renderer> value) { }

	}

	private static readonly int DustHeightProperty; //Field offset: 0x0
	[CompilerGenerated]
	[SerializeField]
	private List<RendererGroup> <RendererGroups>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private MaterialInstanceWrapper <MaterialInstanceOwner>k__BackingField; //Field offset: 0x28
	private float _dustHeight; //Field offset: 0x30

	public private MaterialInstanceWrapper MaterialInstanceOwner
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private List<RendererGroup> RendererGroups
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private static CarMaterialView() { }

	public CarMaterialView() { }

	public void ChangeLightProbesMode(LightProbeUsage lightProbeUsage) { }

	[CompilerGenerated]
	public MaterialInstanceWrapper get_MaterialInstanceOwner() { }

	[CompilerGenerated]
	public List<RendererGroup> get_RendererGroups() { }

	public override List<Renderer> GetRenderers() { }

	public void Reset() { }

	[CompilerGenerated]
	private void set_MaterialInstanceOwner(MaterialInstanceWrapper value) { }

	[CompilerGenerated]
	private void set_RendererGroups(List<RendererGroup> value) { }

	public void SetDustHeight(float height) { }

}

