using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using System.Xml.Linq;
using System.Xml;

namespace SerializationApp
{
    public class XmlService
    {
        private readonly string filePath = "pcs.xml";

        public PCCollection CreateTenPCs()
        {
            PCCollection collection = new PCCollection();

            for (int i = 1; i <= 10; i++)
            {
                collection.PCcs.Add(new PC(
                    i,
                    $"Model_{i}",
                    $"SN{i:000}",
                    i % 2 == 0 ? "Laptop" : "Desktop"
                ));
            }

            return collection;
        }

        public void PrintPCs(PCCollection collection)
        {
            foreach (var pc in collection.PCcs)
            {
                pc.Print();
            }
        }

        public void SerializeToXml(PCCollection collection)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(PCCollection));

            using (FileStream fs = new FileStream(filePath, FileMode.Create))
            {
                serializer.Serialize(fs, collection);
            }

            Console.WriteLine("Objects were successfully serialized to XML.");
        }

        public void ReadXmlFile()
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine("XML file was not found.");
                return;
            }

            string xmlContent = File.ReadAllText(filePath);
            Console.WriteLine(xmlContent);
        }

        public PCCollection DeserializeFromXml()
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine("XML file was not found.");
                return null;
            }

            XmlSerializer serializer = new XmlSerializer(typeof(PCCollection));

            using (FileStream fs = new FileStream(filePath, FileMode.Open))
            {
                PCCollection collection = (PCCollection)serializer.Deserialize(fs);
                return collection;
            }
        }


        public void FindAllModelsWithXDocument()
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine("XML file was not found.");
                return;
            }

            XDocument doc = XDocument.Load(filePath);

            var models = doc.Root?
                .Elements("PC")
                .Select(pc => pc.Attribute("Model")?.Value);

            Console.WriteLine("Model values found with XDocument:");

            foreach (var model in models)
            {
                if (model != null)
                {
                    Console.WriteLine(model);
                }
            }
        }


        public void FindAllModelsWithXmlDocument()
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine("XML file was not found.");
                return;
            }

            XmlDocument doc = new XmlDocument();
            doc.Load(filePath);

            XmlNodeList pcNodes = doc.GetElementsByTagName("PC");

            Console.WriteLine("Model values found with XmlDocument:");

            foreach (XmlNode node in pcNodes)
            {
                if (node.Attributes != null)
                {
                    XmlAttribute modelAttribute = node.Attributes["Model"];

                    if (modelAttribute != null)
                    {
                        Console.WriteLine(modelAttribute.Value);
                    }
                }
            }
        }

        public void UpdateAttributeWithXDocument(string attributeName, int elementNumber, string newValue)
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine("XML file was not found.");
                return;
            }

            XDocument doc = XDocument.Load(filePath);

            var pcElements = doc.Root?.Elements("PC").ToList();

            if (pcElements == null || elementNumber < 1 || elementNumber > pcElements.Count)
            {
                Console.WriteLine("Invalid element number.");
                return;
            }

            XElement selectedElement = pcElements[elementNumber - 1];
            XAttribute attribute = selectedElement.Attribute(attributeName);

            if (attribute == null)
            {
                Console.WriteLine("Attribute was not found.");
                return;
            }

            attribute.Value = newValue;
            doc.Save(filePath);

            Console.WriteLine("Attribute value was successfully updated using XDocument.");
        }

        public void UpdateAttributeWithXmlDocument(string attributeName, int elementNumber, string newValue)
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine("XML file was not found.");
                return;
            }

            XmlDocument doc = new XmlDocument();
            doc.Load(filePath);

            XmlNodeList pcNodes = doc.GetElementsByTagName("PC");

            if (elementNumber < 1 || elementNumber > pcNodes.Count)
            {
                Console.WriteLine("Invalid element number.");
                return;
            }

            XmlNode selectedNode = pcNodes[elementNumber - 1];

            if (selectedNode.Attributes == null)
            {
                Console.WriteLine("This element has no attributes.");
                return;
            }

            XmlAttribute attribute = selectedNode.Attributes[attributeName];

            if (attribute == null)
            {
                Console.WriteLine("Attribute was not found.");
                return;
            }

            attribute.Value = newValue;
            doc.Save(filePath);

            Console.WriteLine("Attribute value was successfully updated using XmlDocument.");
        }
    }
}
