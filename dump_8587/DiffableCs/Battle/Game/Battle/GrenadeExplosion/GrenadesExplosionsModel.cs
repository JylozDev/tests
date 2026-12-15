namespace Game.Battle.GrenadeExplosion;

public class GrenadesExplosionsModel
{
	[CompilerGenerated]
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"position", "startTs"})]
	private readonly Queue<ValueTuple`2<Vector3, Int64>> <Explosions>k__BackingField; //Field offset: 0x10
	public Nullable<Vector3> LastFlashExplosionPosition; //Field offset: 0x18

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"position", "startTs"})]
	public Queue<ValueTuple`2<Vector3, Int64>> Explosions
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public GrenadesExplosionsModel() { }

	[CompilerGenerated]
	public Queue<ValueTuple`2<Vector3, Int64>> get_Explosions() { }

}

