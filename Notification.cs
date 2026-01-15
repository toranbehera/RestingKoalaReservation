using System;
using System.Collections.Generic;

namespace RIS
{
    /// <summary>
    /// this class is responsible of sending emails
    /// </summary>
    public class Notification
    {
        // attributes
        private string _title = "";
        public string Title
        {
            get
            {
                return _title;
            }
        }
        private string _content = "";
        public string Content
        {
            get
            {
                return _content;
            }
        }
        private Reservation _reservation = null!;
        public Reservation Reservation
        {
            get
            {
                return _reservation;
            }
        }

        // methods
    }
}