namespace Game.Battle.EntityModel.BreakableColliderSet;

public class BreakableColliderView : MonoBehaviour, IComponentContent
{
	[CompilerGenerated]
	[SerializeField]
	private TargetObjectView <TargetObjectView>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Transform <SoundEmitter>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private MeshRenderer[] <Renderers>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private Material <IdleMaterial>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private Material <BrokenMaterial>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private bool <DisableRenderersWhenBreaking>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private Collider[] <Colliders>k__BackingField; //Field offset: 0x50

	public private Material BrokenMaterial
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Collider[] Colliders
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private bool DisableRenderersWhenBreaking
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private Material IdleMaterial
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private MeshRenderer[] Renderers
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Transform SoundEmitter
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

	public BreakableColliderView() { }

	private override void Content.ContentWrappers.IComponentContent.ResetOnDisposeContent() { }

	[CompilerGenerated]
	public Material get_BrokenMaterial() { }

	[CompilerGenerated]
	public Collider[] get_Colliders() { }

	[CompilerGenerated]
	public bool get_DisableRenderersWhenBreaking() { }

	[CompilerGenerated]
	public Material get_IdleMaterial() { }

	[CompilerGenerated]
	public MeshRenderer[] get_Renderers() { }

	[CompilerGenerated]
	public Transform get_SoundEmitter() { }

	[CompilerGenerated]
	public TargetObjectView get_TargetObjectView() { }

	[CompilerGenerated]
	private void set_BrokenMaterial(Material value) { }

	[CompilerGenerated]
	private void set_Colliders(Collider[] value) { }

	[CompilerGenerated]
	private void set_DisableRenderersWhenBreaking(bool value) { }

	[CompilerGenerated]
	private void set_IdleMaterial(Material value) { }

	[CompilerGenerated]
	private void set_Renderers(MeshRenderer[] value) { }

	[CompilerGenerated]
	private void set_SoundEmitter(Transform value) { }

	[CompilerGenerated]
	private void set_TargetObjectView(TargetObjectView value) { }

	public void SetBroken(bool value) { }

}

