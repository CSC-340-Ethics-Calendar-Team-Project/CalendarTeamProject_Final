using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Calendar_TeamProject.Classes;

namespace Calendar_TeamProject
{
    public partial class calendarForm : Form
    {
        // FR 4 and FR 5: Add Event / Create Meeting
        private void addEventButton_Click(object sender, EventArgs e)
        {
            if (calendarScreenAddEventPanel.Visible)
            {
                hideRightPanels();
                return;
            }
            clearAddEventWindow();
            showRightPanel(calendarScreenAddEventPanel);
        }

        private void clearAddEventWindow()
        {
            textBox1.Text = "";
            richTextBox2.Text = "";
            dateTimePicker1.Value = selectedDate;
            dateTimePicker2.Value = DateTime.Today.AddHours(9);
            dateTimePicker3.Value = DateTime.Today.AddHours(10);
            comboBox1.SelectedIndex = 0;
            label25.Visible = false;
        }

        // the participants list is only active when Meeting is selected
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (loggedInUser == null)
            {
                return;
            }
            if (comboBox1.Text == "Meeting" && loggedInUser.role != "MANAGER")
            {
                label25.Text = "Error: only managers can create meetings!";
                label25.Visible = true;
                comboBox1.SelectedIndex = 0;
                return;
            }
            bool isMeeting = (comboBox1.Text == "Meeting");
            addEventParticipantsList.Items.Clear();
            participantChoiceIDs.Clear();
            addEventParticipantsList.Enabled = isMeeting;
            if (isMeeting)
            {
                try
                {
                    List<string> names = new List<string>();
                    ((Manager)loggedInUser).getParticipantChoices(participantChoiceIDs, names);
                    foreach (string name in names)
                    {
                        addEventParticipantsList.Items.Add(name);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Could not load the users: " + ex.Message);
                }
            }
        }

        // the "+" button of the Add Event window
        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                label25.Visible = false;
                string title = textBox1.Text.Trim();
                DateTime date = dateTimePicker1.Value.Date;
                TimeSpan startTime = new TimeSpan(dateTimePicker2.Value.Hour, dateTimePicker2.Value.Minute, 0);
                TimeSpan endTime = new TimeSpan(dateTimePicker3.Value.Hour, dateTimePicker3.Value.Minute, 0);
                bool created;
                if (comboBox1.Text == "Meeting")
                {
                    List<int> participantIDs = new List<int>();
                    foreach (int index in addEventParticipantsList.CheckedIndices)
                    {
                        participantIDs.Add(participantChoiceIDs[index]);
                    }
                    Manager manager = (Manager)loggedInUser;
                    created = manager.createMeeting(title, date, startTime, endTime, richTextBox2.Text, participantIDs) != null;
                }
                else
                {
                    created = loggedInUser.addEvent(title, date, startTime, endTime, richTextBox2.Text);
                }
                if (!created)
                {
                    label25.Text = loggedInUser.lastError;
                    label25.Visible = true;
                    return;
                }
                clearAddEventWindow();
                hideRightPanels();
                renderCalendar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save the event: " + ex.Message);
            }
        }
    }
}
