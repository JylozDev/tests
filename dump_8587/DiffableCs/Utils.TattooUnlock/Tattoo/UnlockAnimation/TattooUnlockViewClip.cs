namespace Tattoo.UnlockAnimation;

public class TattooUnlockViewClip : PlayableAsset, ITimelineClipAsset
{
	public float MinProgress; //Field offset: 0x18
	public float MaxProgress; //Field offset: 0x1C
	public AnimationCurve ProgressCurve; //Field offset: 0x20

	public override ClipCaps clipCaps
	{
		 get { } //Length: 3
	}

	public TattooUnlockViewClip() { }

	public virtual Playable CreatePlayable(PlayableGraph graph, GameObject owner) { }

	public override ClipCaps get_clipCaps() { }

}

