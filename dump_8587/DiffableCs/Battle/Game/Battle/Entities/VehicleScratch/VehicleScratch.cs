namespace Game.Battle.Entities.VehicleScratch;

public struct VehicleScratch
{
	public Vector3 ScratchPosition; //Field offset: 0x0
	public Vector3 ScratchLocalPosition; //Field offset: 0xC
	public Vector3 ScratchNormal; //Field offset: 0x18
	public byte SurfaceType; //Field offset: 0x24
	public IDisposableContent<ParticleSystem> Vfx; //Field offset: 0x28
	public bool IsPlayingSfx; //Field offset: 0x30
	public long SoundScratchEndTime; //Field offset: 0x38
	public long VfxScratchEndTime; //Field offset: 0x40

}

