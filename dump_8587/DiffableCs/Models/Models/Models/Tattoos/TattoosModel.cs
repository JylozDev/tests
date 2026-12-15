namespace Models.Models.Tattoos;

public class TattoosModel
{
	private readonly TattoosData _data; //Field offset: 0x10

	public TattoosModel(TattoosData data) { }

	public void Add(TattooDescription description) { }

	public void Clear() { }

	public bool Contains(TattooDescription description) { }

	public int GetGradeIndex(TattooDescription description) { }

	public void IncGrade(TattooDescription description) { }

	public bool IsMaxGrade(TattooDescription description) { }

	public void Reset(TattooDescription description) { }

	public void SetGrade(TattooDescription description, int gradeIndex) { }

}

