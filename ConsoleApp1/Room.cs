
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace oop.lab3
{
    public class Room
    {
        private readonly int roomNumber;
        private double area;
        private bool checkstatus;
        private static int totalrooms = 0;

        public Room() { }
        public int RoomNumber
        {
            get { return roomNumber; }
        }

        public double Area
        {
            get { return area; }
            set { area = value; }
        }
        public bool StatusValue
        {
            get { return checkstatus; }
            set { checkstatus = value; }
        }

        public Room(int roomNumber, double area)
        {
            this.roomNumber = roomNumber;
            this.area = area;
            this.checkstatus = true;
            totalrooms++;
        }

        public Room(int roomNumber)
        {
            this.roomNumber = roomNumber;
            this.area = 0;
            this.checkstatus = true;
            totalrooms++;
        }

        public bool CheckStatus()
        {
            return this.checkstatus;
        }

        public void ChangeStatus()
        {
            this.checkstatus = !this.checkstatus;
        }

        public static int TotalNum()
        { return totalrooms; }

        public override string ToString()
        {
            string status = "";
            if (this.checkstatus == true)
            {
                status = "free";
            }
            else
            {
                status = "not available";
            }
            return $"Room: {this.roomNumber}, Area: {this.area}, Status: {status}";
        }
    }
}