namespace Models.HitBox.Data;

public class HitBoxCharactersData
{
	public Single[] BonesData; //Field offset: 0x10
	public Single[] CharactersData; //Field offset: 0x18
	public PhysicsBodyId[] CharactersBodyData; //Field offset: 0x20
	public Int32[] CharactersHitBoxIdData; //Field offset: 0x28

	public HitBoxCharactersData() { }

}

