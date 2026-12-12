using System.Xml.Serialization;

namespace CabinetHttp;

[XmlRoot("cabinet", Namespace = "http://www.univ-grenoble-alpes.fr/l3miage/medical")]
[Serializable]
public class Cabinet {

    [XmlElement("nom")] public string _Nom { init; get; }
    [XmlElement("adresse")] public Adresse _Adresse { init; get; }
    [XmlArray("infirmiers")] [XmlArrayItem("infirmier")] public List<Infirmier> _Infirmiers { init; get; }
    [XmlArray("patients")] [XmlArrayItem("patient")] public List<Patient> _Patients { init; get; }

    public Cabinet(string nom, Adresse adresse ,List<Infirmier> infirmiers, List<Patient> patients) {
        _Nom = nom;
        _Adresse = adresse;
        _Infirmiers = infirmiers;
        _Patients =patients;
    }

    public Cabinet() {
        _Nom = String.Empty;
        _Adresse = new Adresse();
        _Infirmiers = new List<Infirmier>();
        _Patients = new List<Patient>();
    }

     public override string ToString() {
        return "le cabinet : " + _Nom ;
    }
}