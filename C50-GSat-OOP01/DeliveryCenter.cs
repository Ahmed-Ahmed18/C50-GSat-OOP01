using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSat_OOP01
{
    internal struct DeliveryCenter
    {
        private Shipment[] shipments;

        public DeliveryCenter(int size)
        {
            shipments = new Shipment[size];
        }

        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length)
                {
                    return shipments[index];
                }
                return default;
            }
            set
            {
                if (index >= 0 && index < shipments.Length)
                {
                    shipments[index] = value;
                }
            }
        }

        public Shipment this[string trackingcode]
        {
            get
            {
                foreach (Shipment shipment in shipments)
                {
                    if (shipment.TrackingCode == trackingcode)
                    {
                        return shipment;
                    }
                }
                return default;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < shipments.Length; i++) 
            {
                if (string.IsNullOrWhiteSpace(shipments[i].TrackingCode))
                {
                    shipments[i] = shipment;
                    return true;
                }
            }
            return false;

        }
    }
}
