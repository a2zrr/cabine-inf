using System.Xml;

public static class CabinetXmlReader {
    public static void AnalyseGlobale(string filepath) {
        var settings = new XmlReaderSettings();
        settings.IgnoreWhitespace = true;   // on n'affiche pas les espaces entre les balises

        using (var reader = XmlReader.Create(filepath, settings)) {
            
            Console.WriteLine("Entrée dans le document {0}", filepath);

            while (reader.Read())
                switch (reader.NodeType) {
                    case XmlNodeType.XmlDeclaration:
                        // instructions à exécuter quand le prologue est détecté
                        Console.WriteLine("Déclaration XML trouvée : <?xml {0}?>", reader.Value);
                        break;
                    case XmlNodeType.Comment:
                        Console.WriteLine("Commentaire = <!--{0}-->", reader.Value);
                        break;
                    case XmlNodeType.Element:
                        Console.WriteLine("Début de l'élément {0} ({1} attribut(s))", reader.Name, reader.AttributeCount);

                        // Read() ne s'arrête pas sur les attributs : on les parcourt depuis l'élément
                        while (reader.MoveToNextAttribute())
                            Console.WriteLine("    attribut {0} = {1}", reader.Name, reader.Value);
                        reader.MoveToElement();

                        // un élément vide n'a pas de EndElement
                        if (reader.IsEmptyElement)
                            Console.WriteLine("Fin de l'élément {0}", reader.Name);
                        break;
                    case XmlNodeType.Text:
                        // on trouve du texte
                        Console.WriteLine("    texte : {0}", reader.Value);
                        break;
                    case XmlNodeType.EndElement:
                        // on sort d'un élément
                        Console.WriteLine("Fin de l'élément {0}", reader.Name);
                        break;
                    default:
                        // instructions à exécuter sinon
                        Console.WriteLine("Autre noeud de type {0} de valeur {1}", reader.NodeType, reader.Value);
                        break;
                }

            Console.WriteLine("Sortie du document");
        }
    }

    // récupère le texte de tous les éléments qui s'appellent nomElement
    // exemple : RecupererTextes(f, "nom")              -> tous les noms
    //           RecupererTextes( f, "nom", "infirmier")      -> les noms des infirmiers
    public static List<string> RecupererTextes(string filepath, string nomElement, string? parent = null) {
        List<string> textes = new List<string>();
        bool dansParent = (parent == null);   // pas de parent demande : on cherche partout
        bool dansElement = false;

        using (var reader = XmlReader.Create(filepath)) {
            while (reader.Read())
                switch (reader.NodeType) {
                    case XmlNodeType.Element:
                        if (reader.Name == parent && !reader.IsEmptyElement)
                            dansParent = true;
                        if (reader.Name == nomElement && !reader.IsEmptyElement)
                            dansElement = true;
                        break;
                    case XmlNodeType.Text:
                        if (dansElement && dansParent)
                            textes.Add(reader.Value);
                        break;
                    case XmlNodeType.EndElement:
                        if (reader.Name == parent)
                            dansParent = false;
                        if (reader.Name == nomElement)
                            dansElement = false;
                        break;
                }
        }
        return textes;
    }

    // compte les actes différents a effectuer
    public static int CompterActesDifferents(string filepath) {
        HashSet<string> ids = new HashSet<string>();

        using (var reader = XmlReader.Create(filepath)) {
            while (reader.Read())
                switch (reader.NodeType) {
                    case XmlNodeType.Element:
                        if (reader.IsStartElement("acte"))
                            ids.Add(reader.GetAttribute("id")!);
                        break;
                }
        }
        return ids.Count;
    }
}