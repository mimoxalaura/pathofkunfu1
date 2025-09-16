public interface IPregnable
{
	int id { get; }

	int touchId { get; }

	int jiaoQingId { get; }

	int sex { get; set; }

	int age { get; set; }

	PregnancyData pregnancyData { get; set; }

	int isPregnancy { get; }

	int ChildCount { get; }

	bool IsPregnancy();

	void Pregnancy(int fatherId);

	void ChildBirth();
}
