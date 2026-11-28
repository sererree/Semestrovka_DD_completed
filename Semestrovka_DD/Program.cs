using MiniHttpServer.Framework.Core;
using SemestrovkaDD;

try
{
    App.Initialize();
    var server = new HttpServer();
    server.Start();
    Console.WriteLine("Подземелья и пёсики: http://127.0.0.1:9999");
    Console.WriteLine("Для остановки нажмите Enter.");
    Console.ReadLine();
    server.Stop();
}
catch (Exception ex)
{
    Console.Error.WriteLine("Не удалось запустить приложение: " + ex.Message);
    Console.Error.WriteLine(ex);
}
