using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace Calendar_TeamProject.Classes
{
    public class Calendar
    {
        // Connection settings
        private const string Server = "csitmariadb.eku.edu";
        private const uint Port = 3306;
        private const string Database = "YOUR_DATABASE_NAME";
        private const string User = "YOUR_OWN_USERNAME";
        private const string Password = "YOUR_OWN_PASSWORD";

        // Built once, reused for every connection.
        public static readonly string ConnectionString = new MySqlConnectionStringBuilder
        {
            Server = Server,
            Port = Port,
            Database = Database,
            UserID = User,
            Password = Password,
            ConnectionTimeout = 10
        }.ConnectionString;

        // every search for a user's events starts with this: their own events plus the meetings they attend
        private const string selectEvents = "SELECT e.event_id, e.title, e.event_date, e.start_time, e.end_time, e.description, "
            + "m.event_id AS meeting_id, m.creator_manager_id, m.duration "
            + "FROM ELI_EAIN_events e LEFT JOIN ELI_EAIN_meetings m ON m.event_id = e.event_id "
            + "WHERE (e.calendar_id = @cal OR e.event_id IN (SELECT meeting_id FROM ELI_EAIN_meeting_participants WHERE user_id = @uid)) ";

        public int calendarID { get; private set; }
        public int ownerID { get; private set; }
        public DateTime lastUpdated { get; private set; }

        // finds the calendar that belongs to the user
        public Calendar(int ownerID)
        {
            this.ownerID = ownerID;
            using (MySqlConnection con = new MySqlConnection(ConnectionString))
            {
                con.Open();
                MySqlCommand cmd = new MySqlCommand("SELECT calendar_id, last_updated FROM ELI_EAIN_calendars WHERE owner_id = @owner", con);
                cmd.Parameters.AddWithValue("@owner", ownerID);
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        calendarID = Convert.ToInt32(reader["calendar_id"]);
                        lastUpdated = (DateTime)reader["last_updated"];
                    }
                }
            }
        }

        // saves a new event (or a new meeting with its participants) in one transaction
        public bool addEvent(Event e)
        {
            using (MySqlConnection con = new MySqlConnection(ConnectionString))
            {
                con.Open();
                using (MySqlTransaction tx = con.BeginTransaction())
                {
                    MySqlCommand cmd = new MySqlCommand("INSERT INTO ELI_EAIN_events (calendar_id, title, event_date, start_time, end_time, description) VALUES (@cal, @title, @date, @start, @end, @desc)", con, tx);
                    cmd.Parameters.AddWithValue("@cal", calendarID);
                    cmd.Parameters.AddWithValue("@title", e.title);
                    cmd.Parameters.AddWithValue("@date", e.date.Date);
                    cmd.Parameters.AddWithValue("@start", e.startTime);
                    cmd.Parameters.AddWithValue("@end", e.endTime);
                    cmd.Parameters.AddWithValue("@desc", e.description == null ? (object)DBNull.Value : e.description);
                    cmd.ExecuteNonQuery();
                    e.eventID = (int)cmd.LastInsertedId;

                    Meeting meeting = e as Meeting;
                    if (meeting != null)
                    {
                        meeting.saveMeetingRows(con, tx);
                    }
                    touch(con, tx);
                    tx.Commit();
                }
            }
            return true;
        }

        // saves the changed details of an event on this calendar
        public bool updateEvent(Event e)
        {
            using (MySqlConnection con = new MySqlConnection(ConnectionString))
            {
                con.Open();
                MySqlCommand cmd = new MySqlCommand("UPDATE ELI_EAIN_events SET title = @title, event_date = @date, start_time = @start, end_time = @end, description = @desc WHERE event_id = @id AND calendar_id = @cal", con);
                cmd.Parameters.AddWithValue("@title", e.title);
                cmd.Parameters.AddWithValue("@date", e.date.Date);
                cmd.Parameters.AddWithValue("@start", e.startTime);
                cmd.Parameters.AddWithValue("@end", e.endTime);
                cmd.Parameters.AddWithValue("@desc", e.description == null ? (object)DBNull.Value : e.description);
                cmd.Parameters.AddWithValue("@id", e.eventID);
                cmd.Parameters.AddWithValue("@cal", calendarID);
                bool updated = cmd.ExecuteNonQuery() == 1;
                if (updated)
                {
                    touch(con, null);
                }
                return updated;
            }
        }

        // deletes a personal event (meetings are deleted by Manager.deleteMeeting)
        public bool removeEvent(int eventID)
        {
            using (MySqlConnection con = new MySqlConnection(ConnectionString))
            {
                con.Open();
                MySqlCommand cmd = new MySqlCommand("DELETE FROM ELI_EAIN_events WHERE event_id = @id AND calendar_id = @cal AND event_id NOT IN (SELECT event_id FROM ELI_EAIN_meetings)", con);
                cmd.Parameters.AddWithValue("@id", eventID);
                cmd.Parameters.AddWithValue("@cal", calendarID);
                bool removed = cmd.ExecuteNonQuery() == 1;
                if (removed)
                {
                    touch(con, null);
                }
                return removed;
            }
        }

        // NR 2: true when another event or meeting of this user overlaps the given time
        // (excludeEventID is the event being edited, or 0 for a new event)
        public bool hasConflict(DateTime date, TimeSpan startTime, TimeSpan endTime, int excludeEventID)
        {
            using (MySqlConnection con = new MySqlConnection(ConnectionString))
            {
                con.Open();
                MySqlCommand cmd = new MySqlCommand("SELECT COUNT(*) FROM ELI_EAIN_events e WHERE e.event_date = @date AND e.start_time < @end AND e.end_time > @start AND e.event_id <> @exclude "
                    + "AND (e.calendar_id = @cal OR e.event_id IN (SELECT meeting_id FROM ELI_EAIN_meeting_participants WHERE user_id = @uid))", con);
                cmd.Parameters.AddWithValue("@date", date.Date);
                cmd.Parameters.AddWithValue("@start", startTime);
                cmd.Parameters.AddWithValue("@end", endTime);
                cmd.Parameters.AddWithValue("@exclude", excludeEventID);
                cmd.Parameters.AddWithValue("@cal", calendarID);
                cmd.Parameters.AddWithValue("@uid", ownerID);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        // FR 9: all events of the user between two dates
        public List<Event> getEventsInRange(DateTime rangeStart, DateTime rangeEnd)
        {
            List<Event> events = new List<Event>();
            using (MySqlConnection con = new MySqlConnection(ConnectionString))
            {
                con.Open();
                MySqlCommand cmd = new MySqlCommand(selectEvents + "AND e.event_date BETWEEN @from AND @to ORDER BY e.event_date, e.start_time", con);
                cmd.Parameters.AddWithValue("@cal", calendarID);
                cmd.Parameters.AddWithValue("@uid", ownerID);
                cmd.Parameters.AddWithValue("@from", rangeStart.Date);
                cmd.Parameters.AddWithValue("@to", rangeEnd.Date);
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        events.Add(readEvent(reader));
                    }
                }
            }
            return events;
        }

        // FR 3: every event of the user
        public List<Event> getAllEvents()
        {
            List<Event> events = new List<Event>();
            using (MySqlConnection con = new MySqlConnection(ConnectionString))
            {
                con.Open();
                MySqlCommand cmd = new MySqlCommand(selectEvents + "ORDER BY e.event_date, e.start_time", con);
                cmd.Parameters.AddWithValue("@cal", calendarID);
                cmd.Parameters.AddWithValue("@uid", ownerID);
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        events.Add(readEvent(reader));
                    }
                }
            }
            return events;
        }

        // returns null when the user has no event with this ID
        public Event getEventById(int eventID)
        {
            using (MySqlConnection con = new MySqlConnection(ConnectionString))
            {
                con.Open();
                MySqlCommand cmd = new MySqlCommand(selectEvents + "AND e.event_id = @id", con);
                cmd.Parameters.AddWithValue("@cal", calendarID);
                cmd.Parameters.AddWithValue("@uid", ownerID);
                cmd.Parameters.AddWithValue("@id", eventID);
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return readEvent(reader);
                    }
                }
            }
            return null;
        }

        // turns one row of selectEvents into an Event, or a Meeting when the row has meeting data
        private Event readEvent(MySqlDataReader reader)
        {
            Event e;
            if (reader["meeting_id"] != DBNull.Value)
            {
                Meeting meeting = new Meeting();
                meeting.creatorManagerID = Convert.ToInt32(reader["creator_manager_id"]);
                meeting.duration = Convert.ToInt32(reader["duration"]);
                e = meeting;
            }
            else
            {
                e = new Event();
            }
            e.eventID = Convert.ToInt32(reader["event_id"]);
            e.title = (string)reader["title"];
            e.date = (DateTime)reader["event_date"];
            e.startTime = (TimeSpan)reader["start_time"];
            e.endTime = (TimeSpan)reader["end_time"];
            e.description = reader["description"] == DBNull.Value ? "" : (string)reader["description"];
            return e;
        }

        // records the time of the last change to this calendar
        private void touch(MySqlConnection con, MySqlTransaction tx)
        {
            MySqlCommand cmd = new MySqlCommand("UPDATE ELI_EAIN_calendars SET last_updated = NOW() WHERE calendar_id = @cal", con, tx);
            cmd.Parameters.AddWithValue("@cal", calendarID);
            cmd.ExecuteNonQuery();
            lastUpdated = DateTime.Now;
        }
    }
}
