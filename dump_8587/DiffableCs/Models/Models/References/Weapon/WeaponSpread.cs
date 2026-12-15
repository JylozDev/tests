namespace Models.References.Weapon;

[BinarySerializable]
public class WeaponSpread
{
	[CompilerGenerated]
	private readonly WeaponStateSpread <MovingStand>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly WeaponStateSpread <MovingCrouch>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly WeaponStateSpread <StillStand>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly WeaponStateSpread <StillCrouch>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly WeaponStateSpread <Aimed>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly WeaponStateSpread <InAir>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly float <ShotInc>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly float <TickDec>k__BackingField; //Field offset: 0x44

	public WeaponStateSpread Aimed
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public WeaponStateSpread InAir
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public WeaponStateSpread MovingCrouch
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public WeaponStateSpread MovingStand
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public float ShotInc
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public WeaponStateSpread StillCrouch
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public WeaponStateSpread StillStand
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public float TickDec
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public WeaponSpread(WeaponStateSpread movingStand, WeaponStateSpread movingCrouch, WeaponStateSpread stillStand, WeaponStateSpread stillCrouch, WeaponStateSpread inAir, float shotInc, float tickDec, WeaponStateSpread aimed) { }

	[CompilerGenerated]
	public WeaponStateSpread get_Aimed() { }

	[CompilerGenerated]
	public WeaponStateSpread get_InAir() { }

	[CompilerGenerated]
	public WeaponStateSpread get_MovingCrouch() { }

	[CompilerGenerated]
	public WeaponStateSpread get_MovingStand() { }

	[CompilerGenerated]
	public float get_ShotInc() { }

	[CompilerGenerated]
	public WeaponStateSpread get_StillCrouch() { }

	[CompilerGenerated]
	public WeaponStateSpread get_StillStand() { }

	[CompilerGenerated]
	public float get_TickDec() { }

}

