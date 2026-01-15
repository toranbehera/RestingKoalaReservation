using System.Collections.Generic;
using ConsoleTables;

namespace RIS
{
    public class Table
    {
        // attributes
        private readonly int _tableNum;
        public int TableNum
        {
            get
            {
                return _tableNum;
            }
        }
        private TableStatus _tableStatus;
        private readonly int _maxCapacity;

        public TableStatus TableStatus{
            get{
                return _tableStatus;
            }
        }
        public int MaxCapacity
        {
            get
            {
                return _maxCapacity;
            }
        }

        // constructors
        private List<Reservation> _reservations = new List<Reservation>();
        public List <Reservation> Reservations
        {
            get
            {
                return _reservations;
            }
            set
            {
                _reservations = value;
            }
        }

        public Table(int tableNum, TableStatus tableStatus, int maxCapacity)
        {
            _tableNum = tableNum;
            _tableStatus = tableStatus;
            _maxCapacity = maxCapacity;
        }

        // methods

        /// <summary>
        /// add reservation to this table (done by waiter)
        /// </summary>
        public void AddReservation(Reservation reservation)
        {   
            _reservations.Add(reservation);
            _tableStatus = TableStatus.Reserved;
            Console.WriteLine("Your reservation has been successfully added");
        }

        /// <summary>
        /// remove reservation from this table (done by waiter)
        /// </summary>
        public void RemoveReservation(Reservation reservation)
        {
            _reservations.Remove(reservation);
            if(_reservations.Count == 0){
                _tableStatus = TableStatus.Free;
            }
        }

        /// <summary>
        /// modify table status (done by waiter)
        /// </summary>
        public void SetTableStatus(TableStatus tableStatus)
        {
            _tableStatus = tableStatus;
        }

        /// <summary>
        /// adds table details to a console table (done by waiter)
        /// </summary>
        public void GetTabTableView(ConsoleTable table){
            table.AddRow(TableNum, _tableStatus, _maxCapacity);
        }
    }
}