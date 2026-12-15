namespace Models.Systems;

public class SubstepSystem : IUpdateSystem
{
	private readonly int _substepsCount; //Field offset: 0x10
	private readonly SetTick _substepTick; //Field offset: 0x18
	private readonly List<IUpdateSystem> _systems; //Field offset: 0x20

	public SubstepSystem(int substepsCount, long parentTickPeriod) { }

	public T AddSystem(T system) { }

	private static void SetSubstepTickData(ITick tick, SetTick substepTick, int substepsCount, int substepIndex) { }

	public override void Update(ITick tick) { }

}

