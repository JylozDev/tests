namespace CinemachineTPSO;

public class ZoomCamera : MixingCamera
{
	[SerializeField]
	private float _zoomSpeed; //Field offset: 0x1B8
	[SerializeField]
	private float _zoomPowerSpeed; //Field offset: 0x1BC
	[HideInInspector]
	[SerializeField]
	private float _zoom; //Field offset: 0x1C0
	private CinemachineVirtualCameraBase _zoomInCamera; //Field offset: 0x1C8
	private CinemachineVirtualCameraBase _zoomOutCamera; //Field offset: 0x1D0
	private bool _hasZoomInCamera; //Field offset: 0x1D8
	private bool _hasZoomOutCamera; //Field offset: 0x1D9

	public float Zoom
	{
		 get { } //Length: 9
	}

	public ZoomCamera() { }

	public float get_Zoom() { }

	public void SetZoom(float weight, bool force) { }

	public void SetZoomInCamera(CinemachineVirtualCameraBase vcam) { }

	public void SetZoomOutCamera(CinemachineVirtualCameraBase vcam) { }

}

