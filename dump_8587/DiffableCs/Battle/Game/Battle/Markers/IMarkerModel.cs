namespace Game.Battle.Markers;

public interface IMarkerModel
{

	public bool ForceRemove
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public bool Loop
	{
		 get { } //Length: 0
	}

	public Marker Marker
	{
		 get { } //Length: 0
	}

	public Vector3 Position
	{
		 get { } //Length: 0
	}

	public bool get_ForceRemove() { }

	public bool get_Loop() { }

	public Marker get_Marker() { }

	public Vector3 get_Position() { }

	public void set_ForceRemove(bool value) { }

}

