namespace CabinetHttp;

internal class Program {
     public static void Main(string[] args) {
        CabinetServer server = new CabinetServer("../src/data/");
        server.Start().GetAwaiter().GetResult();
    }
}