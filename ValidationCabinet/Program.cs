using CabinetHttp;

string ns  = "http://www.univ-grenoble-alpes.fr/l3miage/medical";
string xsd = "../src/data/xsd/cabinet.xsd";
string xml = "../src/data/xml/cabinet.xml";

//7.1 : validation du cabinet
await XMLUtils.ValidateXmlFile(ns, xsd, xml);
Console.WriteLine("Fin de la validation");


//6.2.1 : la page de l infirmiere
string idInfirmiere = "001";
XMLUtils.XslTransform(xml, "../src/data/xslt/cabinet.xsl", "../src/data/html/cabinet.html", "destinedId", idInfirmiere);
Console.WriteLine("Page de l'infirmière " + idInfirmiere + " créée : cabinet.html");


//6.2.2 : la fiche d un patient
string patient = "Alécole";
string fichePatient = "../src/data/xml/" + patient + ".xml";

// 1re feuille : cabinet.xml -> Alécole.xml
XMLUtils.XslTransform(xml, "../src/data/xslt/patient_xml.xsl", fichePatient, "destinedName", patient);
await XMLUtils.ValidateXmlFile("", "../src/data/xsd/patient.xsd", fichePatient);

// 2e feuille : Alécole.xml -> patient.html
XMLUtils.XslTransform(fichePatient, "../src/data/xslt/patient_html.xsl", "../src/data/html/patient.html", "destinedName", patient);
Console.WriteLine("Fiche du patient " + patient + " créée : patient.html");


//7.3.1 : XmlReader
Console.WriteLine("7.3.1 AnalyseGlobale");
CabinetXmlReader.AnalyseGlobale(xml);

Console.WriteLine("tous les noms :");
foreach (string nom in CabinetXmlReader.RecupererTextes(xml, "nom"))
    Console.WriteLine(" -> " + nom);

Console.WriteLine("Les noms des infirmiers:");
foreach (string nom in CabinetXmlReader.RecupererTextes(xml, "nom", "infirmier"))
    Console.WriteLine(" -> " + nom);

Console.WriteLine("Nombre d actes différents : " + CabinetXmlReader.CompterActesDifferents(xml));


//7.3.2 : DOM + XPath
Console.WriteLine("7.3.2 Vérifications DOM");
CabinetDOM cabinet = new CabinetDOM(xml);

Console.WriteLine("3 infirmiers : " + (cabinet.count("infirmier") == 3));
Console.WriteLine("4 patients : " + (cabinet.count("patient") == 4));
Console.WriteLine("Adresse complete du cabinet : " + cabinet.hasAdresse("cabinet"));
Console.WriteLine("Adresse complete des patients : " + cabinet.hasAdresse("patient"));
Console.WriteLine("NSS de Pien valide : " + cabinet.numeroSecuValide("Pien"));
Console.WriteLine("Tous les NSS valides : " + cabinet.tousNumerosSecuValides());


//modification avec DOM
Console.WriteLine("7.3.3 Modifications DOM");
string id = cabinet.AjouterInfirmier("Némard", "Jean");
Console.WriteLine("Infirmier Némard Jean ajouté avec l'id " + id);

cabinet.AjouterPatient("Niskotch", "Nicole", "F", "1990-05-14", "290053818510148",
                       "rue des Alpes", "38000", "Grenoble");
cabinet.AjouterVisite("Niskotch", "2026-12-15", id, "101");
Console.WriteLine("Patiente Niskotch Nicole ajoutée avec une visite");
Console.WriteLine("NSS de Niskotch valide : " + cabinet.numeroSecuValide("Niskotch"));

// on enregistre dans un nouveau fichier 
string xmlDom = "../src/data/xml/cabinet_dom.xml";
cabinet.Sauvegarder(xmlDom);
await XMLUtils.ValidateXmlFile(ns, xsd, xmlDom);
Console.WriteLine("Fin de la validation de " + xmlDom);


//7.4.1 : serialisations
Console.WriteLine("7.4.1 Sérialisations");

// a
XMLManager<Adresse> managerAdresse = new XMLManager<Adresse>();
Adresse adresse = new Adresse("rue de la Chimie", "38401", "Grenoble");
adresse._Numero = 60;
managerAdresse.Save("../src/data/xml/adresse_serialisee.xml", adresse);

// b
XMLManager<Infirmier> managerInfirmier = new XMLManager<Infirmier>();
Infirmier infirmier = new Infirmier("001", "Fréchie", "Sarah", "sarah.png");
managerInfirmier.Save("../src/data/xml/infirmier_serialise.xml", infirmier);

// d
AdresseRO adresseRO = new AdresseRO("rue de la Chimie", "38ex79", "Grenoble");
InfirmierRO infirmierRO = new InfirmierRO("004", "Némard", "Jean", "jean.png");
// adresseRO._Rue = "autre rue";   // ne compile pas : on ne peut plus modifier un objet RO


// d) detection a posteriori : AdresseRO ne verifie rien , 38ex79 est accepte
//    on serialise puis on valide le fichier avec le schema : l erreur est detectee
new XMLManager<AdresseRO>().Save("../src/data/xml/adresse_ro.xml", adresseRO);
await XMLUtils.ValidateXmlFile(ns, xsd, "../src/data/xml/adresse_ro.xml");


//7.4.2 : serialisation d une liste d infirmiers
Console.WriteLine("7.4.2 Liste d'infirmiers");
XMLManager<Infirmiers> managerInfirmiers = new XMLManager<Infirmiers>();
Infirmiers infirmiers = new Infirmiers();
infirmiers._Infirmiers.Add(new Infirmier("001", "Fréchie", "Sarah", "sarah.png"));
infirmiers._Infirmiers.Add(new Infirmier("002", "Stické", "Sophie", "sophie.jpg"));
infirmiers._Infirmiers.Add(new Infirmier("003", "Ochon", "Paul", "paul.png"));
managerInfirmiers.Save("../src/data/xml/infirmiers_serialise.xml", infirmiers);
infirmiers = managerInfirmiers.Load("../src/data/xml/infirmiers_serialise.xml");


//7.4.3 et 7.4.4 : serialisation du cabinet
Console.WriteLine("7.4.4 Cabinet");
XMLManager<Cabinet> managerCabinet = new XMLManager<Cabinet>();
Cabinet cabinetObjet = managerCabinet.Load(xml);

// un nouveau patient
Adresse adresseBonnet = new Adresse("rue Lesdiguières", "38000", "Grenoble");
adresseBonnet._Numero = 12;
Patient bonnet = new Patient("Bonnet", "Marie", "F", "1992-11-05", "292113818500743", adresseBonnet);
cabinetObjet._Patients.Add(bonnet);

// une visite pour un patient existant
Visite visite = new Visite("2026-12-16", "002");
visite._Actes.Add(new Acte(101));
Patient pien = cabinetObjet._Patients.Find(p => p._Nom == "Pien")!;
pien._Visites.Add(visite);

// on enregistre dans un nouveau fichier
managerCabinet.Save("../src/data/xml/cabinet_modif.xml", cabinetObjet);