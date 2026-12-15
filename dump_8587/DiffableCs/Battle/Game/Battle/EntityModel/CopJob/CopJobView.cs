namespace Game.Battle.EntityModel.CopJob;

public class CopJobView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private Transform <MarkerRoot>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Vector3 <MapMarkerPosition>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private TargetObjectView <TargetObjectView>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private TalkDialogSceneView <TalkDialogSceneView>k__BackingField; //Field offset: 0x40
	[SerializeField]
	private IdentifiedProperty<TalkDescription> _talkDescription; //Field offset: 0x48

	public private Vector3 MapMarkerPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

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

	public CopJobView() { }

	[CompilerGenerated]
	public Vector3 get_MapMarkerPosition() { }

	[CompilerGenerated]
	public Transform get_MarkerRoot() { }

	public TalkDescription get_Talk() { }

	[CompilerGenerated]
	public TalkDialogSceneView get_TalkDialogSceneView() { }

	[CompilerGenerated]
	public TargetObjectView get_TargetObjectView() { }

	private void OnDrawGizmosSelected() { }

	[CompilerGenerated]
	private void set_MapMarkerPosition(Vector3 value) { }

	[CompilerGenerated]
	private void set_MarkerRoot(Transform value) { }

	[CompilerGenerated]
	private void set_TalkDialogSceneView(TalkDialogSceneView value) { }

	[CompilerGenerated]
	private void set_TargetObjectView(TargetObjectView value) { }

}

