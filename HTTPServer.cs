using System.Net;
using System.Threading.Tasks;
using UnityEngine;

namespace GTStreamUtils;

/// <summary>
/// This handles all the web serving for GTStreamUtils (for OBS and other software)
/// </summary>
public static class HttpServer
{
	private const string Prefix = "http://localhost:7184/";
	private static HttpListener _listener = new();

	private static string WrapPlainText(string plainText) =>
		$"<!DOCTYPE html><html lang=\"en\"><head><title>GTStreamUtils</title></head><body><p>{plainText}</p></body></html>";

	private static void ReturnHttpContent(string content, ref HttpListenerResponse response)
	{
		var buffer = System.Text.Encoding.UTF8.GetBytes(content);
		response.ContentLength64 = buffer.Length;
		var output = response.OutputStream;
		
		output.Write(buffer, 0, buffer.Length);
	}
	
	private static void Run()
	{
		_listener.Start();
		
		Debug.Log($"Server opened @ \"{Prefix}\"");
		
		while (true)
		{
			var context = _listener.GetContext();

			var request = context.Request;
			var response = context.Response;

			if (!request.IsLocal && !SecuritySettings.AllowNonLocalRequests)
			{
				// Don't give out any data (security)
				response.StatusCode = (int)HttpStatusCode.Forbidden;
				response.Close();

				continue;
			}

			response.ContentType = "text/html";

			if (request.HttpMethod == "GET")
			{
				switch (request.Url.AbsolutePath)
				{
					case "/":
						ReturnHttpContent(WrapPlainText("GTStreamUtils is running. See docs for usage details."),
							ref response);
						break;
					case "/code":
						ReturnHttpContent(WrapPlainText(Main.RoomCode), ref response);

						break;
					case "/playercount":
						var pre = request.QueryString["pre"] ?? "";
						var post = request.QueryString["post"] ?? "";

						ReturnHttpContent(WrapPlainText($"{pre}{Main.PlayerCount}{post}"), ref response);
						break;
					default:
						response.StatusCode = (int)HttpStatusCode.NotFound;
						break;
				}
			}

			if (request.HttpMethod == "POST")
			{
				if (request.IsLocal && request.Url.AbsolutePath == "/kill")
				{
					response.StatusCode = (int)HttpStatusCode.Accepted;
					response.Close();

					break;
				}
			}

			response.Close();
		}
		
		_listener.Close();
	}
	
	public static void Start()
	{
		_listener = new HttpListener();
		_listener.Prefixes.Add(Prefix);

		var server = Task.Run(Run);

		Application.wantsToQuit += () =>
		{
			// kill server when game closes
			server.Dispose();
			return true;
		};
	}
}