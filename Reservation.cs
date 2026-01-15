using System.Collections.Generic;
using System.Runtime.InteropServices;
using ConsoleTables;

namespace RIS
{
    public class Reservation
    {
        // attributes
        private readonly string _reservationID;
        public string ReservationID
        {
            get
            {
                return _reservationID;
            }
        }
        
        // constructors
        private Customer _customer;

        public Customer Customer{
            get{
                return _customer;
            }
        }        
        private ReservationStatus _reservationStatus;
        public ReservationStatus ReservationStatus
        {
            get
            {
                return _reservationStatus;
            }
            set
            {
                _reservationStatus = value;
            }
        }
        // time for check in
        private readonly DateTime _checkInTime;
        public DateTime CheckInTime
        {
            get
            {
                return _checkInTime;
            }
        }
        private readonly int _numOfPax;
        public int NumOfPax
        {
            get
            {
                return _numOfPax;
            }
        }

        public Reservation(int num, DateTime time, Customer customer){
            _reservationID = GenerateResID(time);
            _numOfPax = num;
            _checkInTime = time;
            _reservationStatus = ReservationStatus.Confirmed;

            _customer = customer;
        }
        
        /// methods

        /// <summary>
        /// generates reservation ID in a format
        /// <summary>
        public string GenerateResID(DateTime time){
            string prefix = "RE";
            string checkInTime = time.ToString("MMddyyyyHHmmssff");

            string resID = prefix + checkInTime;
            return resID;
        }

        
        /// <summary>
        /// modify reservation status (done by waiter)
        /// </summary>
        public void UpdateReservationStatus(ReservationStatus status)
        {
            _reservationStatus = status;
        }

        /// <summary>
        /// adds reservation details to a console table
        /// </summary>
        public void ShowReservation(ConsoleTable table, int tablenum, int index){
            table.AddRow(index, ReservationID, ReservationStatus, tablenum, CheckInTime, NumOfPax, Customer.Fullname, Customer.Phonenumber, Customer.Email);
        }
    }
}