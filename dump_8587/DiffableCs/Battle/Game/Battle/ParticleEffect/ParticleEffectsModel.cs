namespace Game.Battle.ParticleEffect;

[DefaultMember("Item")]
public class ParticleEffectsModel
{
	private int _particleId; //Field offset: 0x10
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"description", "trs"})]
	private readonly Dictionary<Int32, ValueTuple`2<ParticleEffectDescription, Matrix4x4>> _particleEffects; //Field offset: 0x18
	private readonly List<Int32> _addedParticles; //Field offset: 0x20
	private readonly List<Int32> _removedParticles; //Field offset: 0x28
	[CompilerGenerated]
	private readonly ReadOnlyCollection<Int32> <AddedParticles>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly ReadOnlyCollection<Int32> <RemovedParticles>k__BackingField; //Field offset: 0x38

	public ReadOnlyCollection<Int32> AddedParticles
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"description", "trs"})]
	public ValueTuple<ParticleEffectDescription, Matrix4x4> Item
	{
		 get { } //Length: 153
	}

	public ReadOnlyCollection<Int32> RemovedParticles
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ParticleEffectsModel() { }

	public int AddParticle(ParticleEffectDescription description, Matrix4x4 trs) { }

	public void ClearAdded() { }

	public void ClearRemoved() { }

	[CompilerGenerated]
	public ReadOnlyCollection<Int32> get_AddedParticles() { }

	public ValueTuple<ParticleEffectDescription, Matrix4x4> get_Item(int index) { }

	[CompilerGenerated]
	public ReadOnlyCollection<Int32> get_RemovedParticles() { }

	public void RemoveParticle(int id) { }

}

