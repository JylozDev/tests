namespace Tripolygon.UModelerX.Runtime;

[DefaultMember("Item")]
public class SerializableFloatArray
{
	public Single[] array; //Field offset: 0x10

	public Single[] Array
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public float Item
	{
		 get { } //Length: 134
	}

	public int Length
	{
		 get { } //Length: 26
	}

	public SerializableFloatArray() { }

	public SerializableFloatArray(Single[] array) { }

	public Single[] get_Array() { }

	public float get_Item(int index) { }

	public int get_Length() { }

	public int IndexOf(float target) { }

	public void InsertNum(float num, int index) { }

	public int SearchClosestGreater(float target) { }

	public int SearchClosestSmaller(float target) { }

	public void set_Array(Single[] value) { }

}

