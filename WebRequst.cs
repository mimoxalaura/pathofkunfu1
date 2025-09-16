using System;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using UnityEngine;

public class WebRequst : MonoBehaviour
{
	public static WebRequst Instance;

	[HideInInspector]
	private string URLLoginServer = "http://game.shuhesoft.com";

	private string RequsetLogin;

	[HideInInspector]
	public string URLZoneServer;

	private string RequsetRegister;

	private string RequsetServerList;

	private string RequsetLoginZone;

	private string RequsetGetServerTime;

	private string RequsetGetArchives;

	private string RequsetSaveArchives;

	private string RequsetCreateRole;

	private string RequsetEditorUserInfo;

	private string RequsetGeCharacterInfo;

	private string LoginToken = string.Empty;

	private string ZoneToken = string.Empty;

	private void Awake()
	{
		Instance = this;
	}

	private void OnDestroy()
	{
		Instance = null;
	}

	public void Login(string loginName, string pwd, Action<JObject> callback)
	{
		if (RequsetLogin == null)
		{
			RequsetLogin = string.Format("{0}{1}", URLLoginServer, "/loginserver/api/user/login");
		}
		PostData(RequsetLogin, null, new JObject
		{
			{ "loginName", loginName },
			{ "pwd", pwd }
		}, callback);
	}

	public void Register(string userName, string pwd, Action<JObject> callback)
	{
		if (RequsetRegister == null)
		{
			RequsetRegister = string.Format("{0}{1}", URLLoginServer, "/loginserver/api/user/register");
		}
		PostData(RequsetRegister, null, new JObject
		{
			{ "userName", userName },
			{ "pwd", pwd }
		}, callback);
	}

	public void ServerList(Action<JObject> callback)
	{
		if (RequsetServerList == null)
		{
			RequsetServerList = string.Format("{0}{1}", URLLoginServer, "/loginserver/api/zone/list");
		}
		GetData(RequsetServerList, new Dictionary<string, string> { { "login_token", LoginToken } }, callback);
	}

	public void LoginZone(Action<JObject> callback)
	{
		if (RequsetLoginZone == null)
		{
			RequsetLoginZone = string.Format("{0}{1}", URLZoneServer, "/api/character/zoneLogin");
		}
		PostData(RequsetLoginZone, new Dictionary<string, string> { { "login_token", LoginToken } }, null, callback);
	}

	public void GetServerTime(Action<JObject> callback)
	{
		if (RequsetGetServerTime == null)
		{
			RequsetGetServerTime = string.Format("{0}{1}", URLZoneServer, "/api/common/getServerTime");
		}
		PostData(RequsetGetServerTime, new Dictionary<string, string> { { "zone_token", ZoneToken } }, null, callback);
	}

	public void GetArchives(Action<JObject> callback)
	{
		if (RequsetGetArchives == null)
		{
			RequsetGetArchives = string.Format("{0}{1}", URLZoneServer, "/api/archives/getArchives");
		}
		GetData(RequsetGetArchives, new Dictionary<string, string> { { "zone_token", ZoneToken } }, callback);
	}

	public void SaveArchive(string name, string content, Action<JObject> callback, Action callbackError = null)
	{
		if (RequsetSaveArchives == null)
		{
			RequsetSaveArchives = string.Format("{0}{1}", URLZoneServer, "/api/archives/save");
		}
		PostData(RequsetSaveArchives, new Dictionary<string, string> { { "zone_token", ZoneToken } }, new JObject
		{
			{ "name", name },
			{ "content", content }
		}, callback, callbackError);
	}

	public void CreateRole(string firstName, string lastName, int sex, string avatarUrl, Action<JObject> callback)
	{
		if (RequsetCreateRole == null)
		{
			RequsetCreateRole = string.Format("{0}{1}", URLZoneServer, "/api/character/create");
		}
		JObject json = new JObject
		{
			{ "firstName", firstName },
			{ "lastName", lastName },
			{ "sex", sex },
			{ "avatarUrl", avatarUrl }
		};
		PostData(RequsetCreateRole, new Dictionary<string, string> { { "login_token", LoginToken } }, json, callback);
	}

	public void EditorUserInfo(string firstName, string lastName, int sex, string avatarUrl, Action<JObject> callback)
	{
		if (RequsetEditorUserInfo == null)
		{
			RequsetEditorUserInfo = string.Format("{0}{1}", URLZoneServer, "/api/api/character/edit");
		}
		JObject json = new JObject
		{
			{ "firstName", firstName },
			{ "lastName", lastName },
			{ "sex", sex },
			{ "avatarUrl", avatarUrl }
		};
		PostData(RequsetEditorUserInfo, new Dictionary<string, string> { { "zone_token", ZoneToken } }, json, callback);
	}

	public void GeCharacterInfo(Action<JObject> callback)
	{
		if (RequsetGeCharacterInfo == null)
		{
			RequsetGeCharacterInfo = string.Format("{0}{1}", URLZoneServer, "/api/character/getByCharacterId");
		}
		PostData(RequsetGeCharacterInfo, new Dictionary<string, string> { { "zone_token", ZoneToken } }, null, callback);
	}

	public void PostData(string url, Dictionary<string, string> dicRequstHeader, JObject json, Action<JObject> callback, Action callbackError = null)
	{
		HttpUtil.Instance.PostData(url, dicRequstHeader, json, delegate(JObject jObj)
		{
			if (jObj == null)
			{
				UIManager.Instance.ShowGetItemAddToList(null, "<color=red>网络异常,请检测网络后再试</color>", 0L);
				callbackError?.Invoke();
			}
			else if ((int)jObj["code"] == 1000)
			{
				if (url.Equals(RequsetLogin) || url.Equals(RequsetRegister))
				{
					LoginToken = (string?)jObj["data"];
				}
				else if ((url.Equals(RequsetLoginZone) || url.Equals(RequsetCreateRole)) && !string.IsNullOrEmpty((string?)jObj["data"]))
				{
					ZoneToken = (string?)jObj["data"];
				}
				callback?.Invoke(jObj);
			}
			else
			{
				UIManager.Instance.ShowGetItemAddToList(null, "<color=red>" + (string?)jObj["msg"] + "</color>", 0L);
				callbackError?.Invoke();
			}
		});
	}

	public void GetData(string url, Dictionary<string, string> dicRequstHeader, Action<JObject> callback)
	{
		HttpUtil.Instance.GetData(url, dicRequstHeader, delegate(JObject jObj)
		{
			if (jObj == null)
			{
				UIManager.Instance.ShowGetItemAddToList(null, "<color=red>网络异常,请检测网络后再试</color>", 0L);
			}
			else if ((int)jObj["code"] == 1000)
			{
				if (url.Equals(RequsetLogin) || url.Equals(RequsetRegister))
				{
					LoginToken = (string?)jObj["data"];
				}
				else if ((url.Equals(RequsetLoginZone) || url.Equals(RequsetCreateRole)) && !string.IsNullOrEmpty((string?)jObj["data"]))
				{
					ZoneToken = (string?)jObj["data"];
				}
				callback(jObj);
			}
			else
			{
				UIManager.Instance.ShowGetItemAddToList(null, "<color=red>" + (string?)jObj["msg"] + "</color>", 0L);
			}
		});
	}
}
