using System.Xml;

public class DOM2Xpath {
    private XmlDocument doc;
    public DOM2Xpath(String filename) {
        doc = new XmlDocument();
        doc.Load(filename);
    }
    
    public XmlNodeList getXPath(String nsPrefix, String nsURI, String expression) {
        XmlNode root = doc.DocumentElement;
        XmlNamespaceManager nsmgr = new XmlNamespaceManager(doc.NameTable);
        nsmgr.AddNamespace(nsPrefix, nsURI);
        return root.SelectNodes(expression, nsmgr);
    }

}