namespace Tattoo.UnlockAnimation;

public class CinemachineDollyClip : PlayableAsset, ITimelineClipAsset
{
	public float StartNormalizedPath; //Field offset: 0x18
	public float EndNormalizedPath; //Field offset: 0x1C

	public override ClipCaps clipCaps
	{
		 get { } //Length: 3
	}

	public CinemachineDollyClip() { }

	public virtual Playable CreatePlayable(PlayableGraph graph, GameObject owner) { }

	public override ClipCaps get_clipCaps() { }

}

