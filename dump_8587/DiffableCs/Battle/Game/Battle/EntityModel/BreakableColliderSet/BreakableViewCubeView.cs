namespace Game.Battle.EntityModel.BreakableColliderSet;

public class BreakableViewCubeView : BreakableBaseView
{
	[CompilerGenerated]
	[SerializeField]
	private MeshRenderer <MeshRendererFar>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private MeshRenderer <MeshRendererLeft>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private MeshRenderer <MeshRendererNear>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private MeshRenderer <MeshRendererRight>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private MeshRenderer <MeshRendererTop>k__BackingField; //Field offset: 0x50
	private Material _material; //Field offset: 0x58

	protected virtual Material Material
	{
		 get { } //Length: 219
	}

	public private MeshRenderer MeshRendererFar
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private MeshRenderer MeshRendererLeft
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private MeshRenderer MeshRendererNear
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private MeshRenderer MeshRendererRight
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private MeshRenderer MeshRendererTop
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public BreakableViewCubeView() { }

	protected virtual Material get_Material() { }

	[CompilerGenerated]
	public MeshRenderer get_MeshRendererFar() { }

	[CompilerGenerated]
	public MeshRenderer get_MeshRendererLeft() { }

	[CompilerGenerated]
	public MeshRenderer get_MeshRendererNear() { }

	[CompilerGenerated]
	public MeshRenderer get_MeshRendererRight() { }

	[CompilerGenerated]
	public MeshRenderer get_MeshRendererTop() { }

	private void OnDestroy() { }

	public virtual void ResetOnDisposeContent() { }

	[CompilerGenerated]
	private void set_MeshRendererFar(MeshRenderer value) { }

	[CompilerGenerated]
	private void set_MeshRendererLeft(MeshRenderer value) { }

	[CompilerGenerated]
	private void set_MeshRendererNear(MeshRenderer value) { }

	[CompilerGenerated]
	private void set_MeshRendererRight(MeshRenderer value) { }

	[CompilerGenerated]
	private void set_MeshRendererTop(MeshRenderer value) { }

	public virtual void SetEnabledMeshRenderer(bool isEnabled) { }

	public virtual void SetLocalBounds(float size) { }

	public virtual void SetProbeUsage(MeshRenderer[] viewRenderers) { }

}

