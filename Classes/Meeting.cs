using System;
using System.Collections.Generic;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Calendar_TeamProject.Classes
{
    public class Meeting : Event
    {
        public int creatorManagerID { get; set; }
        public int duration { get; set; }

        // the users attending the meeting and their email addresses
        private List<int> participantIDs = new List<int>();
        private List<string> participantEmails = new List<string>();

        public Meeting()
        {
        }

        public Meeting(string title, DateTime date, TimeSpan startTime, TimeSpan endTime, string description, int creatorManagerID, List<int> participantIDs)
            : base(title, date, startTime, endTime, description)
        {
            this.creatorManagerID = creatorManagerID;
            this.participantIDs = participantIDs;
            this.duration = (int)(endTime - startTime).TotalMinutes;
        }

        public bool isCreator(int userID)
        {
            return creatorManagerID == userID;
        }

        // saves the meeting and its participants, called by Calendar.addEvent after the event row exists
        public void saveMeetingRows(MySqlConnection con, MySqlTransaction tx)
        {
            MySqlCommand cmd = new MySqlCommand("INSERT INTO ELI_EAIN_meetings (event_id, creator_manager_id, duration) VALUES (@id, @creator, @duration)", con, tx);
            cmd.Parameters.AddWithValue("@id", eventID);
            cmd.Parameters.AddWithValue("@creator", creatorManagerID);
            cmd.Parameters.AddWithValue("@duration", duration);
            cmd.ExecuteNonQuery();

            // adding a row for each participant publishes the meeting to their calendar
            foreach (int participantID in participantIDs)
            {
                MySqlCommand add = new MySqlCommand("INSERT INTO ELI_EAIN_meeting_participants (meeting_id, user_id) VALUES (@meeting, @user)", con, tx);
                add.Parameters.AddWithValue("@meeting", eventID);
                add.Parameters.AddWithValue("@user", participantID);
                add.ExecuteNonQuery();
            }
        }

        // gets the email address of every participant
        private void loadParticipantEmails()
        {
            participantEmails.Clear();
            using (MySqlConnection con = new MySqlConnection(Calendar.ConnectionString))
            {
                con.Open();
                MySqlCommand cmd = new MySqlCommand("SELECT u.email FROM ELI_EAIN_meeting_participants mp JOIN ELI_EAIN_users u ON u.user_id = mp.user_id WHERE mp.meeting_id = @id", con);
                cmd.Parameters.AddWithValue("@id", eventID);
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        participantEmails.Add((string)reader["email"]);
                    }
                }
            }
        }

        // stand-in for the email system: shows who would receive the message
        public void notifyParticipants(string messageType)
        {
            string text = "Meeting \"" + title + "\" on " + date.ToString("MM/dd/yy") + " " + getTimeText();
            if (messageType == "CANCELLATION")
            {
                text = text + " has been cancelled.";
            }
            MessageBox.Show("Cancellation notification sent to: " + string.Join(", ", participantEmails) + "\n\n" + text);
        }

        // deleting the event row also removes the meeting and participant rows (ON DELETE CASCADE),
        // so the meeting disappears from every participant's calendar
        public bool cancel()
        {
            loadParticipantEmails();
            bool deleted;
            using (MySqlConnection con = new MySqlConnection(Calendar.ConnectionString))
            {
                con.Open();
                MySqlCommand cmd = new MySqlCommand("DELETE FROM ELI_EAIN_events WHERE event_id = @id", con);
                cmd.Parameters.AddWithValue("@id", eventID);
                deleted = cmd.ExecuteNonQuery() == 1;
            }
            if (deleted)
            {
                notifyParticipants("CANCELLATION");
            }
            return deleted;
        }
    }
}
