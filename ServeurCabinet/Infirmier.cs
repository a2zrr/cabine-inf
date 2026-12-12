using System.Text.RegularExpressions;
using System.Xml.Serialization;

namespace CabinetHttp;

[XmlType("infirmier")]
[XmlRoot("infirmier", Namespace = "http://www.univ-grenoble-alpes.fr/l3miage/medical")]
[Serializable]
public class Infirmier {
    [XmlElement("nom")] public string _Nom { get; set; }
    [XmlElement("prénom")] public string _Prenom { get; set; }
    [XmlElement("photo")] public string _Photo { get; set; }

    // 7.4.1 c
    [XmlAttribute("id")] public string _Id {
        get => _id;
        set {
            if (!Regex.IsMatch(value, @"^\d{3}$")) throw new System.Exception("Valeur invalide : l'id doit avoir 3 chiffres");
            _id = value;
        }
    }
    private string _id;

    public Infirmier(string id, string nom, string prenom, string photo) {
        _id = String.Empty;
        _Id = id;   // passe par le setter
        _Nom = nom;
        _Prenom = prenom;
        _Photo = photo;
    }

    public Infirmier() {
        _id = String.Empty;
        _Nom = String.Empty;
        _Prenom = String.Empty;
        _Photo = String.Empty;
    }

    public override string ToString() {
        return _Id + " : " + _Prenom + " " + _Nom;
    }
}