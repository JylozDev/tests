namespace CinemachineTPSO;

public struct CameraBlendData
{
	public int CameraIndex; //Field offset: 0x0
	public float BlendTime; //Field offset: 0x4
	public float BlendWeight; //Field offset: 0x8
	public Type Type; //Field offset: 0xC

	public virtual string ToString() { }

}

