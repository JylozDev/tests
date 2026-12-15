//Type is in global namespace

[AddComponentMenu("Wwise/Spatial Audio/AkRoomPortalObstruction")]
[RequireComponent(typeof(AkRoomPortal))]
public class AkRoomPortalObstruction : AkObstructionOcclusion
{
	private AkRoomPortal m_portal; //Field offset: 0x50

	public AkRoomPortalObstruction() { }

	private void Awake() { }

	protected virtual void SetObstructionOcclusion(KeyValuePair<AkAudioListener, ObstructionOcclusionValue> ObsOccPair) { }

	protected virtual void UpdateCurrentListenerList() { }

}

