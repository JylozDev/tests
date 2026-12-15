namespace Game.Global.SkinCenter.Scene;

public class SkinCenterWeaponZoomCamerasView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private CinemachineVirtualCamera <ZoomInCamera>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private CinemachineVirtualCamera <ZoomOutCamera>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private float <CameraSwitchPowerSpeed>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private float <CameraSwitchSpeed>k__BackingField; //Field offset: 0x34

	public private float CameraSwitchPowerSpeed
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float CameraSwitchSpeed
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private CinemachineVirtualCamera ZoomInCamera
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private CinemachineVirtualCamera ZoomOutCamera
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public SkinCenterWeaponZoomCamerasView() { }

	[CompilerGenerated]
	public float get_CameraSwitchPowerSpeed() { }

	[CompilerGenerated]
	public float get_CameraSwitchSpeed() { }

	[CompilerGenerated]
	public CinemachineVirtualCamera get_ZoomInCamera() { }

	[CompilerGenerated]
	public CinemachineVirtualCamera get_ZoomOutCamera() { }

	[CompilerGenerated]
	private void set_CameraSwitchPowerSpeed(float value) { }

	[CompilerGenerated]
	private void set_CameraSwitchSpeed(float value) { }

	[CompilerGenerated]
	private void set_ZoomInCamera(CinemachineVirtualCamera value) { }

	[CompilerGenerated]
	private void set_ZoomOutCamera(CinemachineVirtualCamera value) { }

	public void SetZoomInDistance(float distance) { }

	public void SetZoomOutDistance(float distance) { }

}

