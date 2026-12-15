namespace Epic.OnlineServices.AntiCheatCommon;

internal struct QuatInternal : ISettable<Quat>, IDisposable
{
	private float m_w; //Field offset: 0x0
	private float m_x; //Field offset: 0x4
	private float m_y; //Field offset: 0x8
	private float m_z; //Field offset: 0xC

	public override void Dispose() { }

	public override void Set(ref Quat other) { }

}

