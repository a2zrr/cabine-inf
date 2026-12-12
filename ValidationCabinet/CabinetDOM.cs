using System.Xml;

public class CabinetDOM {
    private const string NS = "http://www.univ-grenoble-alpes.fr/l3miage/medical";
    private DOM2Xpath dom;
    private XmlDocument doc;

        public CabinetDOM(string filename) {
        dom = new DOM2Xpath(filename);
        doc = dom.getXPath("med", NS, "/med:cabinet")[0]!.OwnerDocument!;
    }

    //7.3.2 : vérifications
    // applique un chemin XPath au document et renvoie la NodeList trouvée
    public XmlNodeList getXPath(string expression) {
        return dom.getXPath("med", NS, expression);
    }

    // nombre d'éléments qui s'appellent elementName
    public int count(string elementName) {
        return getXPath("//med:" + elementName).Count;
    }

    // tous les elementName (cabinet, patient) ont ils une adresse complète ?
    public bool hasAdresse(string elementName) {
        XmlNodeList complets = getXPath("//med:" + elementName
            + "[med:adresse/med:rue != '' and med:adresse/med:codePostal != '' and med:adresse/med:ville != '']");
        return complets.Count == count(elementName);
    }

    // le numéro de sécurité sociale de ce patient est il valide ?
    public bool numeroSecuValide(string nomPatient) {
        XmlNodeList patients = getXPath("//med:patient[med:nom = '" + nomPatient + "']");
        if (patients.Count == 0)
            return false;
        return verifierNumero(patients[0]!);
    }

    // tous les numeros de securite sociale sont ils valides ?
    public bool tousNumerosSecuValides() {
        bool tousValides = true;
        foreach (XmlNode patient in getXPath("//med:patient"))
            if (!verifierNumero(patient))
                tousValides = false;
        return tousValides;
    }

    // numéro sur 15 chiffres : sexe (1) année (2) mois (2) département (2) commune (3) ordre (3) clé (2)
    private bool verifierNumero(XmlNode patient) {
        XmlElement p = (XmlElement) patient;
        string sexe      = p.GetElementsByTagName("sexe").Item(0)!.InnerText;
        string naissance = p.GetElementsByTagName("naissance").Item(0)!.InnerText;   // AAAA-MM-JJ
        string numero    = p.GetElementsByTagName("numéro").Item(0)!.InnerText;      // le 1er numéro est le NSS (avant la adresse)

        bool sexeOk  = numero.Substring(0, 1) == (sexe == "M" ? "1" : "2");          // 1 = homme, 2 = femme
        bool anneeOk = numero.Substring(1, 2) == naissance.Substring(2, 2);          // année de naissance
        bool moisOk  = numero.Substring(3, 2) == naissance.Substring(5, 2);          // mois de naissance

        // clé = 97 - (13 premiers chiffres modulo 97)
        long debut = long.Parse(numero.Substring(0, 13));
        bool cleOk = int.Parse(numero.Substring(13, 2)) == 97 - (int)(debut % 97);

        return sexeOk && anneeOk && moisOk && cleOk;
    }

    //7.3.3 : modifications

    // ajoute un infirmier : id = plus grand id + 1 et photo = prenom.png
    // renvoie l id crée
    public string AjouterInfirmier(string nom, string prenom) {
        int max = 0;
        foreach (XmlNode id in getXPath("//med:infirmier/@id"))
            if (int.Parse(id.Value!) > max)
                max = int.Parse(id.Value!);
        string nouvelId = (max + 1).ToString("000");

        XmlElement infirmier = doc.CreateElement("infirmier", NS);
        infirmier.SetAttribute("id", nouvelId);
        infirmier.AppendChild(CreerElement("nom", nom));
        infirmier.AppendChild(CreerElement("prénom", prenom));
        infirmier.AppendChild(CreerElement("photo", prenom.ToLower() + ".png"));

        getXPath("//med:infirmiers")[0]!.AppendChild(infirmier);
        return nouvelId;
    }

    // ajoute un patient, sans visite
    public void AjouterPatient(string nom, string prenom, string sexe, string naissance, string numero,
                               string rue, string codePostal, string ville) {
        XmlElement patient = doc.CreateElement("patient", NS);
        patient.AppendChild(CreerElement("nom", nom));
        patient.AppendChild(CreerElement("prénom", prenom));
        patient.AppendChild(CreerElement("sexe", sexe));
        patient.AppendChild(CreerElement("naissance", naissance));
        patient.AppendChild(CreerElement("numéro", numero));

        XmlElement adresse = doc.CreateElement("adresse", NS);
        adresse.AppendChild(CreerElement("rue", rue));
        adresse.AppendChild(CreerElement("codePostal", codePostal));
        adresse.AppendChild(CreerElement("ville", ville));
        patient.AppendChild(adresse);

        getXPath("//med:patients")[0]!.AppendChild(patient);
    }

    // ajoute une visite au patient
    public void AjouterVisite(string nomPatient, string date, string intervenant, string idActe) {
        XmlElement visite = doc.CreateElement("visite", NS);
        visite.SetAttribute("date", date);
        visite.SetAttribute("intervenant", intervenant);

        XmlElement acte = doc.CreateElement("acte", NS);
        acte.SetAttribute("id", idActe);
        visite.AppendChild(acte);

        getXPath("//med:patient[med:nom = '" + nomPatient + "']")[0]!.AppendChild(visite);
    }

    // enregistre l arbre modifie dans un fichier
    public void Sauvegarder(string filename) {
        doc.Save(filename);
    }

    // crée un element du cabinet
    private XmlElement CreerElement(string nom, string texte) {
        XmlElement element = doc.CreateElement(nom, NS);
        element.InnerText = texte;
        return element;
    }
}