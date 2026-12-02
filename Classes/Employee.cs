using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace Calendar_TeamProject.Classes
{
    public class Employee : User
    {
        public string department { get; protected set; }

        // each employee owns exactly one calendar
        protected Calendar calendar;

        // the message the form shows when an action fails
        public string lastError = "";

        // the dates covered by the last selected calendar view
        public DateTime viewRangeStart;
        public DateTime viewRangeEnd;

        public override bool login(string username, string password)
        {
            if (!base.login(username, password))
            {
                return false;
            }
            using (MySqlConnection con = new MySqlConnection(Calendar.ConnectionString))
            {
                con.Open();
                MySqlCommand cmd = new MySqlCommand("SELECT department FROM ELI_EAIN_users WHERE user_id = @id", con);
                cmd.Parameters.AddWithValue("@id", userID);
                object value = cmd.ExecuteScalar();
                department = (value == null || value == DBNull.Value) ? "" : (string)value;
            }
            calendar = new Calendar(userID);
            return true;
        }

        public override void logOut()
        {
            base.logOut();
            department = null;
            calendar = null;
        }

        // FR 2
        public Event viewEvent(int eventID)
        {
            return calendar.getEventById(eventID);
        }

        // FR 3
        public List<Event> getEventList()
        {
            return calendar.getAllEvents();
        }

        // FR 4
        public bool addEvent(string title, DateTime date, TimeSpan startTime, TimeSpan endTime, string description)
        {
            lastError = "";
            Event newEvent = new Event(title, date, startTime, endTime, description);
            string error = newEvent.validateEventDetails();
            if (error != "")
            {
                lastError = error;
                return false;
            }
            if (calendar.hasConflict(date, startTime, endTime, 0))
            {
                lastError = "Event time conflicts with an existing entry";
                return false;
            }
            return calendar.addEvent(newEvent);
        }

        // FR 6
        public bool editEvent(int eventID, string title, DateTime date, TimeSpan startTime, TimeSpan endTime, string description)
        {
            lastError = "";
            Event editedEvent = calendar.getEventById(eventID);
            if (editedEvent == null || editedEvent is Meeting)
            {
                lastError = "Error: this event cannot be edited!";
                return false;
            }
            editedEvent.updateDetails(title, date, startTime, endTime, description);
            string error = editedEvent.validateEventDetails();
            if (error != "")
            {
                lastError = error;
                return false;
            }
            // NR 2: the event itself is left out of the conflict check
            if (calendar.hasConflict(date, startTime, endTime, eventID))
            {
                lastError = "Event time conflicts with an existing entry";
                return false;
            }
            if (!calendar.updateEvent(editedEvent))
            {
                lastError = "Error: the event could not be saved!";
                return false;
            }
            return true;
        }

        // FR 7
        public bool deleteEvent(int eventID)
        {
            return calendar.removeEvent(eventID);
        }

        // FR 9: sets the date range for Day, Week (Sunday to Saturday) or Month and returns the events in it
        public List<Event> selectCalendarView(string viewType, DateTime selectedDate)
        {
            if (viewType == "Day")
            {
                viewRangeStart = selectedDate.Date;
                viewRangeEnd = selectedDate.Date;
            }
            else if (viewType == "Week")
            {
                viewRangeStart = selectedDate.Date.AddDays(-(int)selectedDate.DayOfWeek);
                viewRangeEnd = viewRangeStart.AddDays(6);
            }
            else
            {
                viewRangeStart = new DateTime(selectedDate.Year, selectedDate.Month, 1);
                viewRangeEnd = viewRangeStart.AddMonths(1).AddDays(-1);
            }
            return calendar.getEventsInRange(viewRangeStart, viewRangeEnd);
        }
    }
}
