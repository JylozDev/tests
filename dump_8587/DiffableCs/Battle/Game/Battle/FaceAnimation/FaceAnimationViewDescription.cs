namespace Game.Battle.FaceAnimation;

public class FaceAnimationViewDescription : ScriptableObject
{
	internal struct Track
	{
		public string BlendShapeName; //Field offset: 0x0
		public AnimationCurve Curve; //Field offset: 0x8

	}

	public List<Track> Tracks; //Field offset: 0x18
	public float Duration; //Field offset: 0x20
	[Min(0.01)]
	public float BodySpeed; //Field offset: 0x24

	public FaceAnimationViewDescription() { }

}

