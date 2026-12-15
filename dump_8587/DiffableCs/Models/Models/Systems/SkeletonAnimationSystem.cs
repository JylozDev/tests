namespace Models.Systems;

public class SkeletonAnimationSystem : System<BattleCharacterModel>
{
	private readonly WorldEntitiesModel _worldEntitiesModel; //Field offset: 0x38
	private readonly ContentCacheModel _contentCacheModel; //Field offset: 0x40
	private readonly SkeletonConfig _skeletonDescription; //Field offset: 0x48

	public SkeletonAnimationSystem(WorldEntitiesModel worldEntitiesModel, ContentCacheModel contentCacheModel, SkeletonConfig skeletonDescription) { }

	protected virtual void Tick(ITick tick) { }

}

