namespace Models.Physics.Shapes.Compound;

[BinarySerializable]
public class CompoundShape
{
	public CompoundShapeBoxItem[] Boxes; //Field offset: 0x10
	public CompoundShapeRoundedBoxItem[] RoundedBoxes; //Field offset: 0x18
	public CompoundShapeHullItem[] Hulls; //Field offset: 0x20

	public int BoxCount
	{
		 get { } //Length: 26
	}

	public int HullCount
	{
		 get { } //Length: 26
	}

	public int RoundedBoxCount
	{
		 get { } //Length: 26
	}

	public CompoundShape(CompoundShapeBoxItem[] boxes, CompoundShapeRoundedBoxItem[] roundedBoxes, CompoundShapeHullItem[] hulls) { }

	public int get_BoxCount() { }

	public int get_HullCount() { }

	public int get_RoundedBoxCount() { }

	public CompoundShapeBoxItem GetBox(int index) { }

	public CompoundShapeHullItem GetHull(int index) { }

	public CompoundShapeRoundedBoxItem GetRoundedBox(int index) { }

}

