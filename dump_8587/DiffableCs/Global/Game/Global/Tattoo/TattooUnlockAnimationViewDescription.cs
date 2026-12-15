namespace Game.Global.Tattoo;

[CreateAssetMenu(fileName = "TattooUnlockAnimationViewDescription", menuName = "ScriptableObjects/ViewDescription/Prison/TattooUnlockAnimationViewDescription", order = 0)]
public class TattooUnlockAnimationViewDescription : ScriptableObject, ISerializationCallbackReceiver
{
	[SerializeField]
	private AssetReferenceT<TimelineAsset> _timelineAsset; //Field offset: 0x18
	[SerializeField]
	public List<Waypoint> Waypoints; //Field offset: 0x20
	[SerializeField]
	private AssetReferenceT<Texture2D> _maleSubsegmentMask; //Field offset: 0x28
	[SerializeField]
	private AssetReferenceT<Texture2D> _femaleSubsegmentMask; //Field offset: 0x30
	[CompilerGenerated]
	[Range(1, 16)]
	[SerializeField]
	private int <SubsegmentCount>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private NotInstantiateLoadedContent<TimelineAsset> <TimelineAsset>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private NotInstantiateLoadedContent<Texture2D> <MaleSubsegmentMask>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private NotInstantiateLoadedContent<Texture2D> <FemaleSubsegmentMask>k__BackingField; //Field offset: 0x50

	public private NotInstantiateLoadedContent<Texture2D> FemaleSubsegmentMask
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private NotInstantiateLoadedContent<Texture2D> MaleSubsegmentMask
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private int SubsegmentCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private NotInstantiateLoadedContent<TimelineAsset> TimelineAsset
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public TattooUnlockAnimationViewDescription() { }

	[CompilerGenerated]
	public NotInstantiateLoadedContent<Texture2D> get_FemaleSubsegmentMask() { }

	[CompilerGenerated]
	public NotInstantiateLoadedContent<Texture2D> get_MaleSubsegmentMask() { }

	[CompilerGenerated]
	public int get_SubsegmentCount() { }

	[CompilerGenerated]
	public NotInstantiateLoadedContent<TimelineAsset> get_TimelineAsset() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_FemaleSubsegmentMask(NotInstantiateLoadedContent<Texture2D> value) { }

	[CompilerGenerated]
	private void set_MaleSubsegmentMask(NotInstantiateLoadedContent<Texture2D> value) { }

	[CompilerGenerated]
	private void set_SubsegmentCount(int value) { }

	[CompilerGenerated]
	private void set_TimelineAsset(NotInstantiateLoadedContent<TimelineAsset> value) { }

}

