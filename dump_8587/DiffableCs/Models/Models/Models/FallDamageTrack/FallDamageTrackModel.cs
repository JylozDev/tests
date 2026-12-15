namespace Models.Models.FallDamageTrack;

public class FallDamageTrackModel
{
	private readonly IPrimitiveData<Boolean> _fallDamageTrackActive; //Field offset: 0x10
	private readonly IPrimitiveData<Single> _fallDamageTrackStartPositionY; //Field offset: 0x18

	public bool IsActive
	{
		 get { } //Length: 70
	}

	public float StartPositionY
	{
		 get { } //Length: 181
	}

	public FallDamageTrackModel(IPrimitiveData<Boolean> fallDamageTrackActive, IPrimitiveData<Single> fallDamageTrackStartPositionY) { }

	public bool get_IsActive() { }

	public float get_StartPositionY() { }

	public void Start(float positionY) { }

	public void Stop() { }

}

