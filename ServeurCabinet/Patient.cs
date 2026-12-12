using System.Text.RegularExpressions;
using System.Xml.Serialization;

namespace CabinetHttp;

[XmlType("patient")]
[XmlRoot("patient", Namespace = "http://www.univ-grenoble-alpes.fr/l3miage/medical")]
[Serializable]
public class Patient {

    [XmlElement("nom")] public string _Nom { get; set; }
    [XmlElement("prénom")] public string _Prenom { get; set; }

    // 7.4.3 le sexe est M ou F
    [XmlElement("sexe")] public string _Sexe {
        get => _sexe;
        set {
            if (value != "M" && value != "F") throw new System.Exception("Valeur invalide : le sexe doit être M ou F");
            _sexe = value;
        }
    }
    private string _sexe;

    [XmlElement("naissance")] public string _Naissance { get; set; }

    // 7.4.3 le NSS 1 ou 2 puis 14 chiffre
    [XmlElement("numéro")] public string _Numero {
        get => _numero;
        set {
            if (!Regex.IsMatch(value, @"^[12][0-9]{14}$")) throw new System.Exception("Valeur invalide : numéro de sécurité sociale");
            _numero = value;
        }
    }
    private string _numero;

    [XmlElement("adresse")] public Adresse _Adresse { get; set; }
    [XmlElement("visite")] public List<Visite> _Visites { get; set; }

    public Patient(string nom, string prenom, string sexe, string naissance, string numero, Adresse adresse) {
        _sexe = String.Empty;
        _numero = String.Empty;
        _Nom = nom;
        _Prenom = prenom;
        _Sexe = sexe;
        _Naissance = naissance;
        _Numero = numero;
        _Adresse = adresse;
        _Visites = new List<Visite>();
    }

    public Patient() {
        _Nom = String.Empty;
        _Prenom = String.Empty;
        _sexe = String.Empty;
        _Naissance = String.Empty;
        _numero = String.Empty;
        _Adresse = new Adresse();
        _Visites = new List<Visite>();
    }

    public override string ToString() {
        return _Prenom + " " + _Nom + " (" + _Numero + ")";
    }
}