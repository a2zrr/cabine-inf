using System.Xml.Serialization;

namespace CabinetHttp;

[XmlRoot("infirmiers", Namespace = "http://www.univ-grenoble-alpes.fr/l3miage/medical")]
[Serializable]
public class Infirmiers {

    [XmlElement("infirmier")] public List<Infirmier> _Infirmiers { get; set; }

    public Infirmiers(List<Infirmier> infirmiers) {
        _Infirmiers = infirmiers;
    }

    public Infirmiers() {
        _Infirmiers = new List<Infirmier>();
    }

    public override string ToString() {
        return "les infirmiers : " + _Infirmiers.Count;
    }
}