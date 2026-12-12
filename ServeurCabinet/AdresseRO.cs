using System.Xml.Serialization;

namespace CabinetHttp;

// 7.4.1 Adresse immuable 
[XmlRoot("adresse", Namespace = "http://www.univ-grenoble-alpes.fr/l3miage/medical")]
[Serializable]
public class AdresseRO {

    [XmlElement("étage")] public int? _Etage { init; get; }
    [XmlElement("numéro")] public int? _Numero { init; get; }
    [XmlElement("rue")] public string _Rue { init; get; }
    [XmlElement("codePostal")] public string _CodePostal { init; get; }
    [XmlElement("ville")] public string _Ville { init; get; }

    public bool ShouldSerialize_Etage() => _Etage.HasValue;
    public bool ShouldSerialize_Numero() => _Numero.HasValue;

    public AdresseRO(string rue, string codePostal, string ville) {
        _Rue = rue;
        _CodePostal = codePostal;
        _Ville = ville;
    }

    public AdresseRO() {
        _Rue = String.Empty;
        _CodePostal = String.Empty;
        _Ville = String.Empty;
    }

    public override string ToString() {
        return "adress :  " + _Etage + " " +_Numero + " " + _Rue + " " + _CodePostal + " " + _Ville;
    }
}