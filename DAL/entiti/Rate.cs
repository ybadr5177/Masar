using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.entiti
{
    public class Rate :BaseEntiti
    {

        public string Address_Ar { get; set; }
        public string Address_EN { get; set; }

        public string imageName { get; set; }


        //private int _year;

        // Constructor to set the initial year
        //public Example(int year)
        //{
        //    _year = year;
        //}

        // Read-only property to calculate years difference
        //public int YearsSince
        //{
        //    get
        //    {
        //        int currentYear = DateTime.Now.Year;
        //        return currentYear - _year;
        //    }
        //}

        // Property to get or set the year
        //public int Year
        //{
        //    get
        //    {
        //        int currentYear = DateTime.Now;
        //        return currentYear - _year;
        //    }
        //    set { _year = value; }
        //}


        private int _startYear; // Field to store the user-provided year

        // Property to set the year and calculate the years since
        public int YearsSince
        {
            get
            {
                int currentYear = DateTime.Now.Year;
                return currentYear - _startYear;
            }
            set
            {
                if (value > DateTime.Now.Year)
                {
                    throw new ArgumentException("The year cannot be in the future.");
                }
                _startYear = value;
            }
        }
    }
}

