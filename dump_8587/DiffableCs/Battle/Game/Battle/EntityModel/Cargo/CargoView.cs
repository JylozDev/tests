namespace Game.Battle.EntityModel.Cargo;

public class CargoView : MonoBehaviour, IComponentContent
{
	[CompilerGenerated]
	[SerializeField]
	private Collider <Collider>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Transform <HintPosition>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private Transform <BreakVfxParent>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private GameObject <BreakVfxDecal>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private MeshRenderer[] <BreakVfxRenderers>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private Transform <TimerParent>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private GameObject <View>k__BackingField; //Field offset: 0x50

	public private GameObject BreakVfxDecal
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Transform BreakVfxParent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private MeshRenderer[] BreakVfxRenderers
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Collider Collider
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Transform HintPosition
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Transform TimerParent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private GameObject View
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CargoView() { }

	private override void Content.ContentWrappers.IComponentContent.ResetOnDisposeContent() { }

	[CompilerGenerated]
	public GameObject get_BreakVfxDecal() { }

	[CompilerGenerated]
	public Transform get_BreakVfxParent() { }

	[CompilerGenerated]
	public MeshRenderer[] get_BreakVfxRenderers() { }

	[CompilerGenerated]
	public Collider get_Collider() { }

	[CompilerGenerated]
	public Transform get_HintPosition() { }

	[CompilerGenerated]
	public Transform get_TimerParent() { }

	[CompilerGenerated]
	public GameObject get_View() { }

	[CompilerGenerated]
	private void set_BreakVfxDecal(GameObject value) { }

	[CompilerGenerated]
	private void set_BreakVfxParent(Transform value) { }

	[CompilerGenerated]
	private void set_BreakVfxRenderers(MeshRenderer[] value) { }

	[CompilerGenerated]
	private void set_Collider(Collider value) { }

	[CompilerGenerated]
	private void set_HintPosition(Transform value) { }

	[CompilerGenerated]
	private void set_TimerParent(Transform value) { }

	[CompilerGenerated]
	private void set_View(GameObject value) { }

	public void SetCameraCollisionsEnabled(bool value) { }

	public void SetLocalPosition(Vector3 position, Quaternion orientation) { }

	public void SetVisibleView(bool visible) { }

}

