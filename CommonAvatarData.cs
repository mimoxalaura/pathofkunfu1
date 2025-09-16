public class CommonAvatarData
{
	public int m_sex = 1;

	public int m_bodyIndex;

	public string m_imageName = "";

	public int m_fineTuningNum;

	public int m_imageIndex = 1;

	public string GetFullLengthIconName()
	{
		return m_imageName + "_icon";
	}
}
