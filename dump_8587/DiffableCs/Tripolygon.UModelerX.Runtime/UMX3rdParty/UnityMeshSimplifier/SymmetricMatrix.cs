namespace UMX3rdParty.UnityMeshSimplifier;

[DefaultMember("Item")]
public struct SymmetricMatrix
{
	public double m0; //Field offset: 0x0
	public double m1; //Field offset: 0x8
	public double m2; //Field offset: 0x10
	public double m3; //Field offset: 0x18
	public double m4; //Field offset: 0x20
	public double m5; //Field offset: 0x28
	public double m6; //Field offset: 0x30
	public double m7; //Field offset: 0x38
	public double m8; //Field offset: 0x40
	public double m9; //Field offset: 0x48

	public double Item
	{
		 get { } //Length: 216
	}

	public SymmetricMatrix(double c) { }

	public SymmetricMatrix(double m0, double m1, double m2, double m3, double m4, double m5, double m6, double m7, double m8, double m9) { }

	public SymmetricMatrix(double a, double b, double c, double d) { }

	public double Determinant(int a11, int a12, int a13, int a21, int a22, int a23, int a31, int a32, int a33) { }

	internal double Determinant1() { }

	internal double Determinant2() { }

	internal double Determinant3() { }

	internal double Determinant4() { }

	public double get_Item(int index) { }

	public static SymmetricMatrix op_Addition(SymmetricMatrix a, SymmetricMatrix b) { }

}

