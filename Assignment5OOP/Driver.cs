using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment3OOP
{
    internal class Driver
    {
        private string driverId;
        private string fullName;
        private string phoneNumber;

        public Driver(string driverId, string fullName, string phoneNumber)
        {
            this.driverId = driverId;
            this.fullName = fullName;
            this.phoneNumber = phoneNumber;
        }

        public string DriverId
        {
            get { return driverId; }
            set
            {
                if (!string.IsNullOrEmpty(value) && !string.IsNullOrWhiteSpace(value))
                {
                    driverId = value;
                }
            }
        }

        public string FullName
        {
            get { return fullName; }
            set
            {
                if (!string.IsNullOrEmpty(value) && !string.IsNullOrWhiteSpace(value))
                {
                    fullName = value;
                }
            }
        }

        public string PhoneNumber
        {
            get { return phoneNumber; }
            set
            {
                if (!string.IsNullOrEmpty(value) && !string.IsNullOrWhiteSpace(value))
                {
                    phoneNumber = value;
                }
            }
        }

    }
}
