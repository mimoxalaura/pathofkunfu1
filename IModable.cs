public interface IModable
{
	ModHandle Handle { get; set; }

	string guid { get; set; }

	void Init();

	bool IsLoadFinish();

	bool IsOnProjEdit();

	void Load();

	void Save();

	void Dispose();
}
