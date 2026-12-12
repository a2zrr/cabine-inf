using System.Text.RegularExpressions;
using System.Xml.Serialization;

namespace CabinetHttp;

[XmlRoot("adresse", Namespace = "http://www.univ-grenoble-alpes.fr/l3miage/medical")]
[Serializable]
public class Adresse {

    [XmlElement("étage")] public int? _Etage { get; set; }

    // 7.4.1 c
    [XmlElement("numéro")] public int? _Numero {
        get => _numero;
        set {
            if (value <= 0) throw new System.Exception("Valeur invalide : le numero de rue doit être positif");
            _numero = value;
        }
    }
    private int? _numero;

    [XmlElement("rue")] public string _Rue { get; set; }

    // 7.4.1 c
    [XmlElement("codePostal")] public string _CodePostal {
        get => _codePostal;
        set {
            if (!Regex.IsMatch(value, @"^\d{5}$")) throw new System.Exception("Valeur invalide : le code postal doit avoir 5 chiffres");
            _codePostal = value;
        }
    }
    private string _codePostal;

    [XmlElement("ville")] public string _Ville { get; set; }

    public bool ShouldSerialize_Etage() => _Etage.HasValue;
    public bool ShouldSerialize_Numero() => _Numero.HasValue;

    public Adresse(string rue, string codePostal, string ville) {
        _Rue = rue;
        _codePostal = String.Empty;
        _CodePostal = codePostal;   // passe par le verifiér
        _Ville = ville;
    }

    public Adresse() {
        _Rue = String.Empty;
        _codePostal = String.Empty;
        _Ville = String.Empty;
    }

    public override string ToString() {
        return "adress :  " + _Etage + " " +_Numero + " " + _Rue + " " + _CodePostal + " " + _Ville;
    }
}