using System.Text.RegularExpressions;
using System.Xml.Serialization;

namespace CabinetHttp;

[Serializable]
public class Visite {
    [XmlElement("acte")] public List<Acte> _Actes { get; set; }
    [XmlAttribute("date")] public string _Date { get; set; }

    // 7.4.3 
    [XmlAttribute("intervenant")] public string? _Intervenant {
        get => _intervenant;
        set {
            if (value != null && !Regex.IsMatch(value, @"^\d{3}$")) throw new System.Exception("Valeur invalide : l'intervenant doit avoir 3 chiffres");
            _intervenant = value;
        }
    }
    private string? _intervenant;

    public Visite(string date, string? intervenant) {
        _Date = date;
        _Intervenant = intervenant;
        _Actes = new List<Acte>();
    }
    public Visite() {
        _Date = String.Empty;
        _intervenant = null;
        _Actes = new List<Acte>();
    }

    public override string ToString() {
        return _Date + " - intervenant " + _Intervenant;
    }
}