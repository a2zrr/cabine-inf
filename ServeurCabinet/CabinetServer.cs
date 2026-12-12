using System.Net;

namespace CabinetHttp;

public class CabinetServer {

    private const string Prefix = "http://localhost:8080/";

    private readonly string _data;

    public CabinetServer(string data) {
        _data = data;
    }

    //Cette methode instancie un listener HTTP et attend les requetes
    public async Task Start() {
        HttpListener listener = new HttpListener();
        listener.Prefixes.Add(Prefix);
        listener.Start();
        Console.WriteLine("serveur demarre sur " + Prefix);
        while (true) {
            HttpListenerContext context = await listener.GetContextAsync();
            await HandleRequest(context);   // une requete à la fois
        }
    }

    //Cette méthode gere une requete et lui répond
    private async Task HandleRequest(HttpListenerContext context) {
        HttpListenerRequest req = context.Request;
        HttpListenerResponse res = context.Response;
        string path = req.Url!.AbsolutePath;   // le chemin, sans ?id=... ou ?nom=...
        Console.WriteLine(req.HttpMethod + " " + path);

        try {
            string fichier;
            switch (path) {

                case "/cabinet":
                    fichier = _data + "xml/cabinet.xml";
                    break;

                case "/infirmiere":
                    string id = req.QueryString["id"] ?? "001";
                    fichier = _data + "html/cabinet.html";
                    XMLUtils.XslTransform(_data + "xml/cabinet.xml", _data + "xslt/cabinet.xsl", fichier, "destinedId", id);
                    break;

                case "/patient":
                    string nom = req.QueryString["nom"] ?? "Alécole";
                    string fichePatient = _data + "xml/" + nom + ".xml";
                    fichier = _data + "html/patient.html";
                    XMLUtils.XslTransform(_data + "xml/cabinet.xml", _data + "xslt/patient_xml.xsl", fichePatient, "destinedName", nom);
                    XMLUtils.XslTransform(fichePatient, _data + "xslt/patient_html.xsl", fichier, "destinedName", nom);
                    break;

                case var p when p.StartsWith("/css/") || p.StartsWith("/js/"):
                    fichier = _data + path.Substring(1);
                    break;

                default:
                    fichier = "";
                    break;
            }

            if (File.Exists(fichier)) {
                res.ContentType = TypeDeContenu(fichier);
                byte[] contenu = File.ReadAllBytes(fichier);
                await res.OutputStream.WriteAsync(contenu, 0, contenu.Length);
            }
            else {
                res.StatusCode = 404;   // ressource inconnue
            }
        }
        catch (Exception e) {
            res.StatusCode = 500;   // erreur pendant la transformation
            Console.WriteLine("erreur : " + e.Message);
        }
        finally {
            res.Close();
        }
    }

    // le type du fichier renvoyé, d'après son extension
    private static string TypeDeContenu(string fichier) {
        if (fichier.EndsWith(".html")) return "text/html; charset=utf-8";
        if (fichier.EndsWith(".xml"))  return "application/xml; charset=utf-8";
        if (fichier.EndsWith(".css"))  return "text/css; charset=utf-8";
        if (fichier.EndsWith(".js"))   return "text/javascript; charset=utf-8";
        return "application/octet-stream";
    }
}