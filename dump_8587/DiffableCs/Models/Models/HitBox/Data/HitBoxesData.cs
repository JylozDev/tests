namespace Models.HitBox.Data;

public class HitBoxesData
{
	public long TickIndex; //Field offset: 0x10
	public HitBoxShapesData Shapes; //Field offset: 0x18
	public PhysicsLinkedListData<HitBoxData> HitBoxes; //Field offset: 0x20
	public int HitBoxesPartsSize; //Field offset: 0x28
	public HitBoxPartData[] HitBoxesParts; //Field offset: 0x30

	public HitBoxesData() { }

}

