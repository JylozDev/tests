namespace Game.Battle.EntityModel.BreakableColliderSet;

public class BreakableSimpleView : BreakableBaseView
{
	[CompilerGenerated]
	[SerializeField]
	private MeshRenderer <MeshRenderer>k__BackingField; //Field offset: 0x30
	private Material _material; //Field offset: 0x38

	protected virtual Material Material
	{
		 get { } //Length: 156
	}

	public private MeshRenderer MeshRenderer
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public BreakableSimpleView() { }

	protected virtual Material get_Material() { }

	[CompilerGenerated]
	public MeshRenderer get_MeshRenderer() { }

	private void OnDestroy() { }

	public virtual void ResetOnDisposeContent() { }

	[CompilerGenerated]
	private void set_MeshRenderer(MeshRenderer value) { }

	public virtual void SetEnabledMeshRenderer(bool isEnabled) { }

	public virtual void SetLocalBounds(float size) { }

	public virtual void SetProbeUsage(MeshRenderer[] viewRenderers) { }

}

