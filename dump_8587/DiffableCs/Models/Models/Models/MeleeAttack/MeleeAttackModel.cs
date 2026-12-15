namespace Models.Models.MeleeAttack;

public class MeleeAttackModel
{
	private readonly IPrimitiveData<Int64> _hitTs; //Field offset: 0x10
	private readonly IPrimitiveData<Byte> _surfaceHit; //Field offset: 0x18

	public long EndTs
	{
		 get { } //Length: 143
	}

	public long HitTs
	{
		 get { } //Length: 70
		 set { } //Length: 88
	}

	public bool IsActive
	{
		 get { } //Length: 127
	}

	public byte SurfaceHit
	{
		 get { } //Length: 70
		 set { } //Length: 228
	}

	public MeleeAttackModel(IPrimitiveData<Int64> hitTs, IPrimitiveData<Byte> surfaceHit) { }

	public long get_EndTs() { }

	public long get_HitTs() { }

	public bool get_IsActive() { }

	public byte get_SurfaceHit() { }

	public void set_HitTs(long value) { }

	public void set_SurfaceHit(byte value) { }

}

