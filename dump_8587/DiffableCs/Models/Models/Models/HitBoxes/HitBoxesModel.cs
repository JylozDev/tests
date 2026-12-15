namespace Models.Models.HitBoxes;

public class HitBoxesModel
{
	private IHitBoxesDataCollection _hitBoxesDataCollection; //Field offset: 0x10
	[CompilerGenerated]
	private readonly HitBoxesInfoModel <HitBoxesInfo>k__BackingField; //Field offset: 0x18

	public IHitBoxesDataCollection HitBoxesDataCollection
	{
		 get { } //Length: 5
	}

	public HitBoxesInfoModel HitBoxesInfo
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public HitBoxesModel() { }

	[CompilerGenerated]
	private HitBoxesData <Initialize>b__6_0() { }

	public HitBoxesData BuildNewData(int startShapesCapacity = 32, int startHitBoxesCapacity = 32) { }

	public void Free() { }

	private void Free(HitBoxesData data) { }

	public IHitBoxesDataCollection get_HitBoxesDataCollection() { }

	[CompilerGenerated]
	public HitBoxesInfoModel get_HitBoxesInfo() { }

	public void Initialize(int collectionSize) { }

}

