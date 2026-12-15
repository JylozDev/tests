namespace Epic.OnlineServices.AntiCheatCommon;

internal struct Vec3fInternal : ISettable<Vec3f>, IDisposable
{
	private float m_x; //Field offset: 0x0
	private float m_y; //Field offset: 0x4
	private float m_z; //Field offset: 0x8

	public override void Dispose() { }

	public override void Set(ref Vec3f other) { }

}

