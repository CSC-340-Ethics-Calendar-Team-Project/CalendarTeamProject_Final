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
        // FR 6: Edit Event
        private void viewEventEditButton_Click(object sender, EventArgs e)
        {
            editEventTitleTextBox.Text = selectedEvent.title;
            editEventDatePicker.Value = selectedEvent.date;
            editEventStartPicker.Value = DateTime.Today.Add(selectedEvent.startTime);
            editEventEndPicker.Value = DateTime.Today.Add(selectedEvent.endTime);
            editEventNotesBox.Text = selectedEvent.description;
            editEventErrorLabel.Visible = false;
            showRightPanel(calendarScreenEditEventPanel);
        }

        private void editEventSaveButton_Click(object sender, EventArgs e)
        {
            try
            {
                string title = editEventTitleTextBox.Text.Trim();
                DateTime date = editEventDatePicker.Value.Date;
                TimeSpan startTime = new TimeSpan(editEventStartPicker.Value.Hour, editEventStartPicker.Value.Minute, 0);
                TimeSpan endTime = new TimeSpan(editEventEndPicker.Value.Hour, editEventEndPicker.Value.Minute, 0);
                if (!loggedInUser.editEvent(selectedEvent.eventID, title, date, startTime, endTime, editEventNotesBox.Text))
                {
                    // stay on the edit screen
                    editEventErrorLabel.Text = loggedInUser.lastError;
                    editEventErrorLabel.Visible = true;
                    return;
                }
                hideRightPanels();
                renderCalendar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save the changes: " + ex.Message);
            }
        }

        private void editEventCancelButton_Click(object sender, EventArgs e)
        {
            hideRightPanels();
        }

        // FR 7: Delete Event
        private void viewEventDeleteButton_Click(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show("Are you sure you want to delete this event? Press OK to confirm.", "Delete Event", MessageBoxButtons.OKCancel);
            if (answer != DialogResult.OK)
            {
                hideRightPanels();
                return;
            }
            try
            {
                if (!loggedInUser.deleteEvent(selectedEvent.eventID))
                {
                    MessageBox.Show("The event could not be deleted.");
                }
                hideRightPanels();
                renderCalendar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not delete the event: " + ex.Message);
            }
        }

        // FR 8: Delete Meeting
        private void viewEventDeleteMeetingButton_Click(object sender, EventArgs e)
        {
            try
            {
                Meeting meeting = (Meeting)selectedEvent;
                if (!meeting.isCreator(loggedInUser.userID))
                {
                    MessageBox.Show("Unauthorized: Only the organizing manager can delete this meeting");
                    hideRightPanels();
                    return;
                }
                Manager manager = (Manager)loggedInUser;
                if (!manager.deleteMeeting(meeting.eventID))
                {
                    MessageBox.Show("The meeting could not be deleted.");
                }
                hideRightPanels();
                renderCalendar();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not delete the meeting: " + ex.Message);
            }
        }
    }
}
