namespace Game.Global.SkinCenter.Customization.Views;

public class CharacterCustomizationViewModel
{
	private Mesh[] _beardMeshLods; //Field offset: 0x10
	private Mesh[] _bodyMeshLods; //Field offset: 0x18
	private Mesh[] _strapMeshLods; //Field offset: 0x20
	private Mesh[] _hairMeshLods; //Field offset: 0x28
	private Mesh[] _headMeshLods; //Field offset: 0x30
	private Mesh[] _browsMeshLods; //Field offset: 0x38
	private Mesh[] _eyelashesMeshLods; //Field offset: 0x40
	private Mesh[] _baldMeshLods; //Field offset: 0x48
	private Mesh[] _bristleMeshLods; //Field offset: 0x50
	private Mesh[] _bagMeshLods; //Field offset: 0x58
	private Mesh[] _maskMeshLods; //Field offset: 0x60
	[CompilerGenerated]
	private Material <BaldMaterial>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private Material <BristleMaterial>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private Material[] <BeardMaterials>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private Material[] <BodyMaterials>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private Material[] <HairMaterials>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private Material <HeadMaterial>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private Material <BrowsMaterial>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private Material <BagMaterial>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private Material <StrapMaterial>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private Material[] <MaskMaterials>k__BackingField; //Field offset: 0xB0
	[CompilerGenerated]
	private Texture2D <MakeupTexture>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	private Texture2D <MarkTexture>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	private Texture2D <MarkNormalMap>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private Texture2D <MarkMaskMap>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	private Material[] <KeychainMaterials>k__BackingField; //Field offset: 0xD8
	[CompilerGenerated]
	private Material <KeychainChainMaterial>k__BackingField; //Field offset: 0xE0
	[CompilerGenerated]
	private Mesh[] <KeychainMeshes>k__BackingField; //Field offset: 0xE8
	[CompilerGenerated]
	private Mesh[] <KeychainRingMeshes>k__BackingField; //Field offset: 0xF0
	[CompilerGenerated]
	private Mesh[] <KeychainChainMeshes>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private Texture2D <TattooTexture>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private int <TattooGrade>k__BackingField; //Field offset: 0x108
	[CompilerGenerated]
	private Vector3 <EyesBoneLeft>k__BackingField; //Field offset: 0x10C
	[CompilerGenerated]
	private Vector3 <EyesBoneRight>k__BackingField; //Field offset: 0x118
	[CompilerGenerated]
	private Vector3 <EyelidPositionOffset>k__BackingField; //Field offset: 0x124
	[CompilerGenerated]
	private Vector3 <BodyBagPositionOffset>k__BackingField; //Field offset: 0x130
	[CompilerGenerated]
	private Vector3 <BagPositionOffset>k__BackingField; //Field offset: 0x13C
	[CompilerGenerated]
	private Vector3 <BagEulerAngles>k__BackingField; //Field offset: 0x148
	[CompilerGenerated]
	private Vector3 <KeychainPositionOffset>k__BackingField; //Field offset: 0x154
	[CompilerGenerated]
	private Vector3 <MaskPosition>k__BackingField; //Field offset: 0x160
	[CompilerGenerated]
	private Vector3 <MaskScale>k__BackingField; //Field offset: 0x16C
	[CompilerGenerated]
	private int <StrapBoneId>k__BackingField; //Field offset: 0x178

	public private Vector3 BagEulerAngles
	{
		[CompilerGenerated]
		 get { } //Length: 25
		[CompilerGenerated]
		private set { } //Length: 22
	}

	public private Material BagMaterial
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Vector3 BagPositionOffset
	{
		[CompilerGenerated]
		 get { } //Length: 25
		[CompilerGenerated]
		private set { } //Length: 22
	}

	public private Material BaldMaterial
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Material[] BeardMaterials
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Vector3 BodyBagPositionOffset
	{
		[CompilerGenerated]
		 get { } //Length: 25
		[CompilerGenerated]
		private set { } //Length: 22
	}

	public private Material[] BodyMaterials
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private Material BristleMaterial
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Material BrowsMaterial
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Vector3 EyelidPositionOffset
	{
		[CompilerGenerated]
		 get { } //Length: 25
		[CompilerGenerated]
		private set { } //Length: 22
	}

	public private Vector3 EyesBoneLeft
	{
		[CompilerGenerated]
		 get { } //Length: 25
		[CompilerGenerated]
		private set { } //Length: 22
	}

	public private Vector3 EyesBoneRight
	{
		[CompilerGenerated]
		 get { } //Length: 25
		[CompilerGenerated]
		private set { } //Length: 22
	}

	public private Material[] HairMaterials
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public bool HasBald
	{
		 get { } //Length: 80
	}

	public bool HasBeard
	{
		 get { } //Length: 30
	}

	public bool HasBristle
	{
		 get { } //Length: 80
	}

	public bool HasHair
	{
		 get { } //Length: 30
	}

	public private Material HeadMaterial
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Material KeychainChainMaterial
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Mesh[] KeychainChainMeshes
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Material[] KeychainMaterials
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Mesh[] KeychainMeshes
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Vector3 KeychainPositionOffset
	{
		[CompilerGenerated]
		 get { } //Length: 25
		[CompilerGenerated]
		private set { } //Length: 22
	}

	public private Mesh[] KeychainRingMeshes
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Texture2D MakeupTexture
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Texture2D MarkMaskMap
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Texture2D MarkNormalMap
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Texture2D MarkTexture
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Material[] MaskMaterials
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private Vector3 MaskPosition
	{
		[CompilerGenerated]
		 get { } //Length: 25
		[CompilerGenerated]
		private set { } //Length: 22
	}

	public private Vector3 MaskScale
	{
		[CompilerGenerated]
		 get { } //Length: 25
		[CompilerGenerated]
		private set { } //Length: 22
	}

	public private int StrapBoneId
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private Material StrapMaterial
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private int TattooGrade
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private Texture2D TattooTexture
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public CharacterCustomizationViewModel() { }

	[CompilerGenerated]
	public Vector3 get_BagEulerAngles() { }

	[CompilerGenerated]
	public Material get_BagMaterial() { }

	[CompilerGenerated]
	public Vector3 get_BagPositionOffset() { }

	[CompilerGenerated]
	public Material get_BaldMaterial() { }

	[CompilerGenerated]
	public Material[] get_BeardMaterials() { }

	[CompilerGenerated]
	public Vector3 get_BodyBagPositionOffset() { }

	[CompilerGenerated]
	public Material[] get_BodyMaterials() { }

	[CompilerGenerated]
	public Material get_BristleMaterial() { }

	[CompilerGenerated]
	public Material get_BrowsMaterial() { }

	[CompilerGenerated]
	public Vector3 get_EyelidPositionOffset() { }

	[CompilerGenerated]
	public Vector3 get_EyesBoneLeft() { }

	[CompilerGenerated]
	public Vector3 get_EyesBoneRight() { }

	[CompilerGenerated]
	public Material[] get_HairMaterials() { }

	public bool get_HasBald() { }

	public bool get_HasBeard() { }

	public bool get_HasBristle() { }

	public bool get_HasHair() { }

	[CompilerGenerated]
	public Material get_HeadMaterial() { }

	[CompilerGenerated]
	public Material get_KeychainChainMaterial() { }

	[CompilerGenerated]
	public Mesh[] get_KeychainChainMeshes() { }

	[CompilerGenerated]
	public Material[] get_KeychainMaterials() { }

	[CompilerGenerated]
	public Mesh[] get_KeychainMeshes() { }

	[CompilerGenerated]
	public Vector3 get_KeychainPositionOffset() { }

	[CompilerGenerated]
	public Mesh[] get_KeychainRingMeshes() { }

	[CompilerGenerated]
	public Texture2D get_MakeupTexture() { }

	[CompilerGenerated]
	public Texture2D get_MarkMaskMap() { }

	[CompilerGenerated]
	public Texture2D get_MarkNormalMap() { }

	[CompilerGenerated]
	public Texture2D get_MarkTexture() { }

	[CompilerGenerated]
	public Material[] get_MaskMaterials() { }

	[CompilerGenerated]
	public Vector3 get_MaskPosition() { }

	[CompilerGenerated]
	public Vector3 get_MaskScale() { }

	[CompilerGenerated]
	public int get_StrapBoneId() { }

	[CompilerGenerated]
	public Material get_StrapMaterial() { }

	[CompilerGenerated]
	public int get_TattooGrade() { }

	[CompilerGenerated]
	public Texture2D get_TattooTexture() { }

	public Mesh GetBagMeshLod(int index) { }

	public Mesh GetBaldMeshLod(int index) { }

	public Mesh GetBeardMeshLod(int index) { }

	public Mesh GetBodyMeshLod(int index) { }

	public Mesh GetBristleMeshLod(int index) { }

	public Mesh GetBrowsMeshLod(int index) { }

	public Mesh GetEyelashesMeshLod(int index) { }

	public Mesh GetHairMeshLod(int index) { }

	public Mesh GetHeadMeshLod(int index) { }

	public Mesh GetMaskMeshLod(int index) { }

	public Mesh GetStrapMeshLod(int index) { }

	[CompilerGenerated]
	private void set_BagEulerAngles(Vector3 value) { }

	[CompilerGenerated]
	private void set_BagMaterial(Material value) { }

	[CompilerGenerated]
	private void set_BagPositionOffset(Vector3 value) { }

	[CompilerGenerated]
	private void set_BaldMaterial(Material value) { }

	[CompilerGenerated]
	private void set_BeardMaterials(Material[] value) { }

	[CompilerGenerated]
	private void set_BodyBagPositionOffset(Vector3 value) { }

	[CompilerGenerated]
	private void set_BodyMaterials(Material[] value) { }

	[CompilerGenerated]
	private void set_BristleMaterial(Material value) { }

	[CompilerGenerated]
	private void set_BrowsMaterial(Material value) { }

	[CompilerGenerated]
	private void set_EyelidPositionOffset(Vector3 value) { }

	[CompilerGenerated]
	private void set_EyesBoneLeft(Vector3 value) { }

	[CompilerGenerated]
	private void set_EyesBoneRight(Vector3 value) { }

	[CompilerGenerated]
	private void set_HairMaterials(Material[] value) { }

	[CompilerGenerated]
	private void set_HeadMaterial(Material value) { }

	[CompilerGenerated]
	private void set_KeychainChainMaterial(Material value) { }

	[CompilerGenerated]
	private void set_KeychainChainMeshes(Mesh[] value) { }

	[CompilerGenerated]
	private void set_KeychainMaterials(Material[] value) { }

	[CompilerGenerated]
	private void set_KeychainMeshes(Mesh[] value) { }

	[CompilerGenerated]
	private void set_KeychainPositionOffset(Vector3 value) { }

	[CompilerGenerated]
	private void set_KeychainRingMeshes(Mesh[] value) { }

	[CompilerGenerated]
	private void set_MakeupTexture(Texture2D value) { }

	[CompilerGenerated]
	private void set_MarkMaskMap(Texture2D value) { }

	[CompilerGenerated]
	private void set_MarkNormalMap(Texture2D value) { }

	[CompilerGenerated]
	private void set_MarkTexture(Texture2D value) { }

	[CompilerGenerated]
	private void set_MaskMaterials(Material[] value) { }

	[CompilerGenerated]
	private void set_MaskPosition(Vector3 value) { }

	[CompilerGenerated]
	private void set_MaskScale(Vector3 value) { }

	[CompilerGenerated]
	private void set_StrapBoneId(int value) { }

	[CompilerGenerated]
	private void set_StrapMaterial(Material value) { }

	[CompilerGenerated]
	private void set_TattooGrade(int value) { }

	[CompilerGenerated]
	private void set_TattooTexture(Texture2D value) { }

	public void SetBag(Material bagMaterial, Mesh[] bagMeshLods, Vector3 bodyBagPositionOffset, Vector3 bagPositionOffset, Vector3 bagEulerAngles, Vector3 bagKeychainPositionOffset) { }

	public void SetBagStrap(Material strapMaterial, Mesh[] strapMeshLods, int strapBoneId) { }

	public void SetBeard(Material[] beardMaterials, Mesh[] beardMeshLods) { }

	public void SetBody(Material[] bodyMaterials, Mesh[] bodyMeshLods) { }

	public void SetBristle(Material bristleMaterial) { }

	public void SetHair(Material[] hairMaterials, Material baldMaterial, Mesh[] hairMeshLods) { }

	public void SetHead(Material headMaterial, Material browsMaterial, Vector3 eyesBoneLeft, Vector3 eyesBoneRight, Vector3 eyelidPositionOffset, Mesh[] headMeshLods, Mesh[] browsMeshLods, Mesh[] eyelashesMeshLods, Mesh[] baldMeshLods, Mesh[] bristleMeshLods) { }

	public void SetKeychain(Material[] keychainMaterials, Material keychainChainMaterial, Mesh[] keychainMeshes, Mesh[] keychainRings, Mesh[] keychainChains) { }

	public void SetMakeup(Texture2D makeupTexture) { }

	public void SetMark(Texture2D markTexture, Texture2D markNormalMap, Texture2D markMaskMap) { }

	public void SetMask(Material[] maskMaterials, Mesh[] maskMeshLods, Vector3 localPosition, Vector3 localScale) { }

	public void SetNoBag() { }

	public void SetNoBagStrap() { }

	public void SetNoBeard() { }

	public void SetNoKeychain() { }

	public void SetNoMask() { }

	public void SetTattoo(Texture2D tattooTexture, int tattooGrade) { }

}

