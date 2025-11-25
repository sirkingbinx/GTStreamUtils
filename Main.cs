using BepInEx;

namespace GTStreamUtils;

[BepInPlugin("bingus.gtstreamutils", "GTStreamUtils", "1.0.0")]
public class Main : BaseUnityPlugin
{
	public static string RoomCode
	{
		get
		{
			if (!NetworkSystem.Instance.InRoom)
				return "Disconnected";

			if (!NetworkSystem.Instance.SessionIsPrivate ||
			    (NetworkSystem.Instance.SessionIsPrivate && SecuritySettings.ShowPrivateCodes))
				return NetworkSystem.Instance.RoomName;

			return "";
		}
	}
	
	public static string PlayerCount => NetworkSystem.Instance.InRoom ? $"{NetworkSystem.Instance.RoomPlayerCount} / 10" : "";

	private void Start()
	{
		SecuritySettings.AllowNonLocalRequests = Config.Bind("Security", "AllowNonLocalRequests", false, "Allow other computers besides your own to request information from GTStreamUtils").Value;
		SecuritySettings.ShowPrivateCodes = Config.Bind("Security", "ShowPrivateCodes", true, "Display private codes on the /code page").Value;
		
		GorillaTagger.OnPlayerSpawned(HttpServer.Start);
	}
}