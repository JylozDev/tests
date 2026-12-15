namespace Game.Battle.Entities.Player.Debug;

public class DebugEntityIdView : MonoBehaviour
{
	[SerializeField]
	private bool _enabled; //Field offset: 0x20
	[Min(0)]
	[SerializeField]
	private float _distance; //Field offset: 0x24
	[Range(1, 90)]
	[SerializeField]
	private float _coneHalfAngle; //Field offset: 0x28

	public float ConeHalfAngle
	{
		 get { } //Length: 6
	}

	public float Distance
	{
		 get { } //Length: 6
	}

	public bool IsEnabled
	{
		 get { } //Length: 5
		 set { } //Length: 4
	}

	public float SqrDistance
	{
		 get { } //Length: 10
	}

	public DebugEntityIdView() { }

	public float get_ConeHalfAngle() { }

	public float get_Distance() { }

	public bool get_IsEnabled() { }

	public float get_SqrDistance() { }

	public void set_IsEnabled(bool value) { }

}

