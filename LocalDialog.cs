using System;
using System.Runtime.InteropServices;
using UnityEngine;

public class LocalDialog
{
	public string DisplayName;

	public string Title;

	[DllImport("Comdlg32.dll", CharSet = CharSet.Auto, SetLastError = true, ThrowOnUnmappableChar = true)]
	public static extern bool GetOpenFileName([In][Out] OpenFileName ofn);

	[DllImport("user32.dll")]
	public static extern IntPtr GetForegroundWindow();

	public static void GetStorageFolderName(string title, Action<string> callback = null)
	{
		OpenFileName openFileName = new OpenFileName();
		openFileName.file = new string(new char[2000]);
		openFileName.title = title;
		IntPtr pidl = OpenFileName.SHBrowseForFolder(openFileName);
		char[] array = new char[2000];
		for (int i = 0; i < 2000; i++)
		{
			array[i] = '\0';
		}
		openFileName.dlgOwner = GetForegroundWindow();
		OpenFileName.SHGetPathFromIDList(pidl, array);
		string text = new string(array);
		text = text.Substring(0, text.IndexOf('\0'));
		if (callback != null)
		{
			Debug.Log(text);
			callback(text);
		}
	}

	public static void GetLocalFileName(string title, string filter, string defExt = "*", Action<string> callback = null)
	{
		OpenFileName openFileName = new OpenFileName();
		openFileName.structSize = Marshal.SizeOf(openFileName);
		openFileName.filter = filter;
		openFileName.file = new string(new char[2000]);
		openFileName.maxFile = openFileName.file.Length;
		openFileName.fileTitle = new string(new char[64]);
		openFileName.maxFileTitle = openFileName.fileTitle.Length;
		openFileName.initialDir = Environment.GetFolderPath(Environment.SpecialFolder.MyComputer);
		openFileName.title = title;
		openFileName.defExt = defExt;
		openFileName.flags = 530952;
		openFileName.dlgOwner = GetForegroundWindow();
		if (GetOpenFileName(openFileName) && callback != null)
		{
			Debug.Log(openFileName.file);
			callback(openFileName.file);
		}
	}
}
