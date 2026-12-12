using System.Xml.Serialization;

namespace CabinetHttp;

// 7.4.1 d) class infirmier immuable 
[XmlRoot("infirmier", Namespace = "http://www.univ-grenoble-alpes.fr/l3miage/medical")]
[Serializable]
public class InfirmierRO {
    [XmlElement("nom")] public string _Nom { init; get; }
    [XmlElement("prénom")] public string _Prenom { init; get; }
    [XmlElement("photo")] public string _Photo { init; get; }
    [XmlAttribute("id")] public string _Id { init; get; }

    public InfirmierRO(string id, string nom, string prenom, string photo) {
        _Id = id;
        _Nom = nom;
        _Prenom = prenom;
        _Photo = photo;
    }

    public InfirmierRO() {
        _Id = String.Empty;
        _Nom = String.Empty;
        _Prenom = String.Empty;
        _Photo = String.Empty;
    }

    public override string ToString() {
        return _Id + " : " + _Prenom + " " + _Nom;
    }
}