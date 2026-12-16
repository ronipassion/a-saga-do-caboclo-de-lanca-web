using System;
using System.IO;
using UnityEngine;

public class GooglePlayDownloader
{
	private static string PUBLIC_KEY;

	private static AndroidJavaClass detectAndroidJNI;

	private static AndroidJavaClass Environment;

	private const string Environment_MEDIA_MOUNTED = "mounted";

	private static string obb_package;

	private static int obb_version;

	static GooglePlayDownloader()
	{
		PUBLIC_KEY = "MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEAtw0/ncC04KlxaFwYPEORujEPpjbPW4/KOg2xpUALBdbAhObYtw31cczMpksknEG/3GEDAudXXVQH/zxNKU3MndJTmb+KfKIpnRucxGv2ntts6kQiffOg5APk5YCdWZfQpzpqfrlbvBf8gs8oHYf3SQ1+Jnf737apZq+txqXeznizer3CEQVELP25AtkL0vQBhGHwyVO/Jwmvsph8JyfGr6H6YE5xjE5QQt0xbkPIlaUT3VfiIo7mpDuAl3q8XvxczqJ0B5q2/8n9RZLk2CBrof5LXSymN4YwmCZ6C6b8K2hympsvVCdgsAqvQ8eTCrrdQxhomEvHfdAOoYCzHxGs9wIDAQAB";
		if (!RunningOnAndroid())
		{
			return;
		}
		Environment = new AndroidJavaClass("android.os.Environment");
		using AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.plugin.downloader.UnityDownloaderService");
		androidJavaClass.SetStatic("BASE64_PUBLIC_KEY", PUBLIC_KEY);
		androidJavaClass.SetStatic("SALT", new byte[20]
		{
			1, 43, 244, 255, 54, 98, 156, 244, 43, 2,
			248, 252, 9, 5, 150, 148, 223, 45, 255, 84
		});
	}

	public static bool RunningOnAndroid()
	{
		if (detectAndroidJNI == null)
		{
			detectAndroidJNI = new AndroidJavaClass("android.os.Build");
		}
		return detectAndroidJNI.GetRawClass() != IntPtr.Zero;
	}

	public static string GetExpansionFilePath()
	{
		populateOBBData();
		if (Environment.CallStatic<string>("getExternalStorageState", new object[0]) != "mounted")
		{
			return null;
		}
		using AndroidJavaObject androidJavaObject = Environment.CallStatic<AndroidJavaObject>("getExternalStorageDirectory", new object[0]);
		string arg = androidJavaObject.Call<string>("getPath", new object[0]);
		return string.Format("{0}/{1}/{2}", arg, "Android/obb", obb_package);
	}

	public static string GetMainOBBPath(string expansionFilePath)
	{
		populateOBBData();
		if (expansionFilePath == null)
		{
			return null;
		}
		string text = $"{expansionFilePath}/main.{obb_version}.{obb_package}.obb";
		if (!File.Exists(text))
		{
			return null;
		}
		return text;
	}

	public static string GetPatchOBBPath(string expansionFilePath)
	{
		populateOBBData();
		if (expansionFilePath == null)
		{
			return null;
		}
		string text = $"{expansionFilePath}/patch.{obb_version}.{obb_package}.obb";
		if (!File.Exists(text))
		{
			return null;
		}
		return text;
	}

	public static void FetchOBB()
	{
		using AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
		AndroidJavaObject androidJavaObject = new AndroidJavaObject("android.content.Intent", @static, new AndroidJavaClass("com.unity3d.plugin.downloader.UnityDownloaderActivity"));
		int num = 65536;
		androidJavaObject.Call<AndroidJavaObject>("addFlags", new object[1] { num });
		androidJavaObject.Call<AndroidJavaObject>("putExtra", new object[2]
		{
			"unityplayer.Activity",
			@static.Call<AndroidJavaObject>("getClass", new object[0]).Call<string>("getName", new object[0])
		});
		@static.Call("startActivity", androidJavaObject);
		if (AndroidJNI.ExceptionOccurred() != IntPtr.Zero)
		{
			Debug.LogError("Exception occurred while attempting to start DownloaderActivity - is the AndroidManifest.xml incorrect?");
			AndroidJNI.ExceptionDescribe();
			AndroidJNI.ExceptionClear();
		}
	}

	private static void populateOBBData()
	{
		if (obb_version != 0)
		{
			return;
		}
		using AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
		AndroidJavaObject @static = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
		obb_package = @static.Call<string>("getPackageName", new object[0]);
		AndroidJavaObject androidJavaObject = @static.Call<AndroidJavaObject>("getPackageManager", new object[0]).Call<AndroidJavaObject>("getPackageInfo", new object[2] { obb_package, 0 });
		obb_version = androidJavaObject.Get<int>("versionCode");
	}
}
