namespace Models.Models.MapVisibleEntity;

public class MapVisibleEntityModel
{
	private readonly MapVisibleEntityData _data; //Field offset: 0x10
	private readonly LocationBoundsModel _locationBoundsModel; //Field offset: 0x18

	public float X
	{
		 get { } //Length: 87
	}

	public float Z
	{
		 get { } //Length: 87
	}

	public MapVisibleEntityModel(MapVisibleEntityData data, LocationBoundsModel locationBoundsModel) { }

	public float get_X() { }

	public float get_Z() { }

	public void Set(int entityId) { }

	public void Unset() { }

	private void UpdateCoordinate(IPrimitiveData<Int32> data, int value) { }

	public void UpdatePosition(float x, float z) { }

}

