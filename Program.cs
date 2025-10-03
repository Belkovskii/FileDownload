// See https://aka.ms/new-console-template for more information
using FileDownload;
using System.Net;
using System.Text;
using static System.Net.WebRequestMethods;


Console.WriteLine("Логин и авторизация..");
Console.WriteLine("Введите host системы: ");
string host = Console.ReadLine();
host += '/';
Console.WriteLine("Введите username: ");
string username = Console.ReadLine();
Console.WriteLine("Введите пароль: ");
string userPassword = Console.ReadLine();

using HttpClientHandler httpClientHandler = new()
{
    Proxy = null,
    UseProxy = false,
    AutomaticDecompression = System.Net.DecompressionMethods.GZip
};
using HttpClient client = new(httpClientHandler);
LoginClient loginClient = new(host, client);
var token = loginClient.LoginAndGetToken(username, userPassword);
if (token == null || token.Length < 5)
{
    Console.WriteLine("Не удалось получить токен");
    Console.ReadKey();
    throw new Exception("Did not get token");
}


//AUTH
AuthClient authClient = new(token, host);
var authToken = await authClient.Auth();
if (authToken == null || authToken.Length < 5)
{
    Console.WriteLine("Не удалось пройти аутентификацию");
    Console.ReadKey();
    throw new Exception("Did not get token");
}
Console.WriteLine("Логин и авторизация прошли успешно");
Console.WriteLine();

var attachmentsParentId = "0198e2ec-b429-78eb-98df-159b47a2d326";
var fileName = "MyFile.jpg";
var path = @"C:\savedFiles\" + fileName;
var downloadEndpoint = $"{host}api/disk/files/{attachmentsParentId}/events/download";
var downloadEndpointGetMethod = $"{host}api/diskauth/files/download/attachment/{attachmentsParentId}";
Console.WriteLine(downloadEndpoint);
CalloutManager calloutManager = new(client, downloadEndpointGetMethod, null, authToken, HttpMethod.Get);
var resultHttpMessage = calloutManager.SendRequest(out HttpStatusCode code);
var bytes = resultHttpMessage.Content.ReadAsByteArrayAsync().Result;
if (code == HttpStatusCode.Found || code.Equals(HttpStatusCode.OK))
{
    Console.WriteLine("file received");
    System.IO.File.WriteAllBytes(path, bytes);
}
else
{
    Console.WriteLine("Error: " + code.ToString());
}
Console.ReadKey();