using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace Calendar_TeamProject.Classes
{
    public class Manager : Employee
    {
        public int managedTeamID { get; private set; }

        public override bool login(string username, string password)
        {
            if (!base.login(username, password))
            {
                return false;
            }
            using (MySqlConnection con = new MySqlConnection(Calendar.ConnectionString))
            {
                con.Open();
                MySqlCommand cmd = new MySqlCommand("SELECT managed_team_id FROM ELI_EAIN_users WHERE user_id = @id", con);
                cmd.Parameters.AddWithValue("@id", userID);
                object value = cmd.ExecuteScalar();
                managedTeamID = (value == null || value == DBNull.Value) ? 0 : Convert.ToInt32(value);
            }
            return true;
        }

        // fills the two lists with users in the manager's department
        public void getParticipantChoices(List<int> ids, List<string> names)
        {
            ids.Clear();
            names.Clear();
            using (MySqlConnection con = new MySqlConnection(Calendar.ConnectionString))
            {
                con.Open();
                MySqlCommand cmd = new MySqlCommand("SELECT user_id, name FROM ELI_EAIN_users WHERE user_id <> @me AND department = @department ORDER BY name", con);
                cmd.Parameters.AddWithValue("@me", userID);
                cmd.Parameters.AddWithValue("@department", department);
                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        ids.Add(Convert.ToInt32(reader["user_id"]));
                        names.Add((string)reader["name"]);
                    }
                }
            }
        }

        // FR 5: returns the new meeting, or null when something is wrong (see lastError)
        public Meeting createMeeting(string title, DateTime date, TimeSpan startTime, TimeSpan endTime, string description, List<int> participantIDs)
        {
            lastError = "";
            Meeting meeting = new Meeting(title, date, startTime, endTime, description, userID, participantIDs);
            string error = meeting.validateEventDetails();
            if (error == "" && (participantIDs == null || participantIDs.Count == 0))
            {
                error = "Error: required fields are not filled!";
            }
            if (error != "")
            {
                lastError = error;
                return null;
            }

            if (!participantsAreInDepartment(participantIDs))
            {
                lastError = "Error: all participants must be in the manager's department!";
                return null;
            }

            // the meeting must not overlap an event of the manager or of any participant
            bool conflict = calendar.hasConflict(date, startTime, endTime, 0);
            foreach (int participantID in participantIDs)
            {
                if (new Calendar(participantID).hasConflict(date, startTime, endTime, 0))
                {
                    conflict = true;
                }
            }
            if (conflict)
            {
                lastError = "Event time conflicts with an existing entry";
                return null;
            }

            calendar.addEvent(meeting);
            return meeting;
        }

        private bool participantsAreInDepartment(List<int> participantIDs)
        {
            HashSet<int> uniqueParticipantIDs = new HashSet<int>(participantIDs);
            if (uniqueParticipantIDs.Count != participantIDs.Count)
            {
                return false;
            }

            List<string> parameterNames = new List<string>();
            using (MySqlConnection con = new MySqlConnection(Calendar.ConnectionString))
            {
                con.Open();
                MySqlCommand cmd = new MySqlCommand();
                cmd.Connection = con;

                for (int i = 0; i < participantIDs.Count; i++)
                {
                    string parameterName = "@participant" + i;
                    parameterNames.Add(parameterName);
                    cmd.Parameters.AddWithValue(parameterName, participantIDs[i]);
                }

                cmd.Parameters.AddWithValue("@department", department);
                cmd.Parameters.AddWithValue("@me", userID);
                cmd.CommandText = "SELECT COUNT(*) FROM ELI_EAIN_users WHERE department = @department AND user_id <> @me AND user_id IN ("
                    + string.Join(", ", parameterNames) + ")";

                return Convert.ToInt32(cmd.ExecuteScalar()) == participantIDs.Count;
            }
        }

        // FR 8: only the manager who created the meeting can delete it
        public bool deleteMeeting(int meetingID)
        {
            Meeting meeting = calendar.getEventById(meetingID) as Meeting;
            if (meeting == null || !meeting.isCreator(userID))
            {
                return false;
            }
            return meeting.cancel();
        }
    }
}
