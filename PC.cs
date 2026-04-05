using System;
using System.Xml.Serialization;
using System.Collections.Generic;

namespace SerializationApp
{
    public class PC
    {
        [XmlAttribute]
        public int ID { get; set; }

        [XmlAttribute]
        public string Model { get; set; }

        [XmlAttribute]
        public string SerialNumber { get; set; }

        [XmlAttribute]
        public string PCType { get; set; }

        public PC()
        {
        }

        public PC(int id, string model, string serialNumber, string pcType)
        {
            ID = id;
            Model = model;
            SerialNumber = serialNumber;
            PCType = pcType;
        }

        public void Print()
        {
            Console.WriteLine($"ID: {ID}, Model: {Model}, SerialNumber: {SerialNumber}, PCType: {PCType}");
        }
    }
}
