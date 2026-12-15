namespace Utils.MeshTransformationTool;

[DefaultMember("Item")]
internal struct Triangle : IEquatable<Triangle>
{
	public int index; //Field offset: 0x0
	public int v0; //Field offset: 0x4
	public int v1; //Field offset: 0x8
	public int v2; //Field offset: 0xC
	public int subMeshIndex; //Field offset: 0x10
	public int va0; //Field offset: 0x14
	public int va1; //Field offset: 0x18
	public int va2; //Field offset: 0x1C
	public double err0; //Field offset: 0x20
	public double err1; //Field offset: 0x28
	public double err2; //Field offset: 0x30
	public double err3; //Field offset: 0x38
	public bool deleted; //Field offset: 0x40
	public bool dirty; //Field offset: 0x41
	public Vector3d n; //Field offset: 0x48

	public int Item
	{
		 get { } //Length: 21
		 set { } //Length: 694
	}

	public Triangle(int index, int v0, int v1, int v2, int subMeshIndex) { }

	public virtual bool Equals(object obj) { }

	public override bool Equals(Triangle other) { }

	public int get_Item(int index) { }

	public void GetAttributeIndices(Int32[] attributeIndices) { }

	public void GetAttributeIndices(NativeArray<Int32> attributeIndices) { }

	public void GetErrors(Double[] err) { }

	public void GetErrors(NativeArray<Double> err) { }

	public virtual int GetHashCode() { }

	public void set_Item(int index, int value) { }

}

