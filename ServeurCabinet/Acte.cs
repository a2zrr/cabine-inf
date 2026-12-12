using System.Xml.Serialization;

namespace CabinetHttp;

[Serializable]
public class Acte {
    [XmlAttribute("id")] public int _Id {
        get => _id;
        set {
            if (value <= 0) throw new System.Exception("Valeur invalide : l'id de l'acte doit etre positif");
            _id = value;
        }
    }
    private int _id;

    public Acte(int id) {
        _Id = id;
    }
    public Acte() {
        _id = 0;
    }
    public override string ToString() {
        return "acte " + _Id;
    }
}