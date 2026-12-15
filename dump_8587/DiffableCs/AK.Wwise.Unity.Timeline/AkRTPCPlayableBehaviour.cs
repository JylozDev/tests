//Type is in global namespace

[Obsolete("This functionality is deprecated as of Wwise v2019.2.0 and will be removed in a future release.")]
public class AkRTPCPlayableBehaviour : PlayableBehaviour
{
	[SerializeField]
	private float RTPCValue; //Field offset: 0x10
	[CompilerGenerated]
	private bool <setRTPCGlobally>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private bool <overrideTrackObject>k__BackingField; //Field offset: 0x15
	[CompilerGenerated]
	private GameObject <rtpcObject>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private RTPC <parameter>k__BackingField; //Field offset: 0x20

	public private bool overrideTrackObject
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public private RTPC parameter
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public private GameObject rtpcObject
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public private bool setRTPCGlobally
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public AkRTPCPlayableBehaviour() { }

	[CompilerGenerated]
	private bool get_overrideTrackObject() { }

	[CompilerGenerated]
	private RTPC get_parameter() { }

	[CompilerGenerated]
	private GameObject get_rtpcObject() { }

	[CompilerGenerated]
	private bool get_setRTPCGlobally() { }

	public virtual void ProcessFrame(Playable playable, FrameData info, object playerData) { }

	[CompilerGenerated]
	public void set_overrideTrackObject(bool value) { }

	[CompilerGenerated]
	public void set_parameter(RTPC value) { }

	[CompilerGenerated]
	public void set_rtpcObject(GameObject value) { }

	[CompilerGenerated]
	public void set_setRTPCGlobally(bool value) { }

}

