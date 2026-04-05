using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace SerializationApp
{
    [XmlRoot("PCCollection")] 
    public class PCCollection
    {
        [XmlElement("PC")]
        public List<PC> PCcs { get; set; } = new List<PC> ();

    }
}
