//Type is in global namespace

public class AkTimelineRtpcPlayableBehaviour : PlayableBehaviour
{
	[SerializeField]
	private float value; //Field offset: 0x10
	[CompilerGenerated]
	private RTPC <RTPC>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <setGlobally>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private GameObject <gameObject>k__BackingField; //Field offset: 0x28

	public GameObject gameObject
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public RTPC RTPC
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public bool setGlobally
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public AkTimelineRtpcPlayableBehaviour() { }

	[CompilerGenerated]
	public GameObject get_gameObject() { }

	[CompilerGenerated]
	public RTPC get_RTPC() { }

	[CompilerGenerated]
	public bool get_setGlobally() { }

	public virtual void ProcessFrame(Playable playable, FrameData frameData, object playerData) { }

	[CompilerGenerated]
	public void set_gameObject(GameObject value) { }

	[CompilerGenerated]
	public void set_RTPC(RTPC value) { }

	[CompilerGenerated]
	public void set_setGlobally(bool value) { }

}

