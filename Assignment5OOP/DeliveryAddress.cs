namespace Assignment1OOP
{
    internal class DeliveryAddress
    {
        private string city;
        private string street;
        private int buildingNumber;

        public string City
        {
            get
            {
                return city;
            }
            set
            {
                if (!string.IsNullOrEmpty(value) && !string.IsNullOrWhiteSpace(value))
                {
                    city = value;
                }
            }
        }
        public string Street
        {
            get
            {
                return street;
            }
            set
            {
                if (!string.IsNullOrEmpty(value) && !string.IsNullOrWhiteSpace(value))
                {
                    street = value;
                }
            }
        }
        public int BuildingNumber
        {
            get
            {
                return buildingNumber;
            }
            set
            {
                if ( value > 0)
                {
                    buildingNumber = value;
                }
            }
        }
        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            this.city = city;
            this.street = street;
            this.buildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return $"{street} {buildingNumber}, {city}";
        }

        public void UpdateAddress(string city, string street, int buildingNumber)
        {
            this.city = city;
            this.street = street;
            this.buildingNumber = buildingNumber;
        }
    }
}
