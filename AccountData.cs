public class AccountData
{
	public string account { get; set; }

	public string pwd { get; set; }

	public AccountData(string _account, string _pwd)
	{
		account = _account;
		pwd = _pwd;
	}
}
