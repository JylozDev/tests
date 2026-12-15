namespace Game.Battle.EntityModel.BreakableColliderSet;

public class BreakableView : BreakableBaseView
{
	[CompilerGenerated]
	[SerializeField]
	private MeshRenderer <MeshRendererIn>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private MeshRenderer <MeshRendererOut>k__BackingField; //Field offset: 0x38
	private Material _material; //Field offset: 0x40

	protected virtual Material Material
	{
		 get { } //Length: 156
	}

	public private MeshRenderer MeshRendererIn
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private MeshRenderer MeshRendererOut
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public BreakableView() { }

	protected virtual Material get_Material() { }

	[CompilerGenerated]
	public MeshRenderer get_MeshRendererIn() { }

	[CompilerGenerated]
	public MeshRenderer get_MeshRendererOut() { }

	private void OnDestroy() { }

	public virtual void ResetOnDisposeContent() { }

	[CompilerGenerated]
	private void set_MeshRendererIn(MeshRenderer value) { }

	[CompilerGenerated]
	private void set_MeshRendererOut(MeshRenderer value) { }

	public virtual void SetEnabledMeshRenderer(bool isEnabled) { }

	public virtual void SetLocalBounds(float size) { }

	public virtual void SetProbeUsage(MeshRenderer[] viewRenderers) { }

}

