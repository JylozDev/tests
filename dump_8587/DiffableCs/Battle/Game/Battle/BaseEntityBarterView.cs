namespace Game.Battle;

public class BaseEntityBarterView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private TargetObjectView <TargetObjectView>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Transform <MarkerRoot>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private TalkDialogSceneView <TalkDialogSceneView>k__BackingField; //Field offset: 0x30
	[SerializeField]
	private IdentifiedProperty<TalkDescription> _talkDescription; //Field offset: 0x38

	public private Transform MarkerRoot
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public TalkDescription Talk
	{
		 get { } //Length: 103
	}

	public private TalkDialogSceneView TalkDialogSceneView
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

	public BaseEntityBarterView() { }

	[CompilerGenerated]
	public Transform get_MarkerRoot() { }

	public TalkDescription get_Talk() { }

	[CompilerGenerated]
	public TalkDialogSceneView get_TalkDialogSceneView() { }

	[CompilerGenerated]
	public TargetObjectView get_TargetObjectView() { }

	[CompilerGenerated]
	private void set_MarkerRoot(Transform value) { }

	[CompilerGenerated]
	private void set_TalkDialogSceneView(TalkDialogSceneView value) { }

	[CompilerGenerated]
	private void set_TargetObjectView(TargetObjectView value) { }

}

