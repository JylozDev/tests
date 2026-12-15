namespace Game.Locations.Coastline;

public class CoastlineView : MonoBehaviour
{
	[SerializeField]
	private Vector3[] _spline; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private GameObject <SoundEmitter>k__BackingField; //Field offset: 0x28

	public private GameObject SoundEmitter
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CoastlineView() { }

	[CompilerGenerated]
	public GameObject get_SoundEmitter() { }

	private static Vector3 GetNearestPoint(Vector3[] coastline, Vector3 c) { }

	private static Vector3 GetNearestPoint(Vector3 a, Vector3 b, Vector3 c) { }

	[CompilerGenerated]
	private void set_SoundEmitter(GameObject value) { }

	public void SetData(GameObject soundEmitter, Vector3[] points) { }

	public void UpdateEmitterPosition(Vector3 targetPosition) { }

}

