using NetXmlProject;
using System.Xml;
using System.Xml.Serialization;
using System.Xml.Linq;


XmlDocument doc = new XmlDocument();
doc.Load("employees.xml");
XmlElement? root = doc.DocumentElement;

/*
XPath

SelectSingleNode()
SelectNodes()
*/

var children = root.SelectNodes("*[@gender='Male']");

foreach(XmlNode child in children)
    Console.WriteLine($"{child.Name}: {child.InnerText}");

