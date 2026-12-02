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
        // FR 2: View Event (selecting an event in the grid)
        private void dayList_SelectedIndexChanged(object sender, EventArgs e)
        {
            ListBox list = (ListBox)sender;
            if (list.SelectedIndex < 0)
            {
                return;
            }
            List<Event> dayEvents = (List<Event>)list.Tag;
            int eventID = dayEvents[list.SelectedIndex].eventID;
            list.ClearSelected();
            showEventDetails(eventID);
        }

        private void showEventDetails(int eventID)
        {
            try
            {
                Event ev = loggedInUser.viewEvent(eventID);
                if (ev == null)
                {
                    MessageBox.Show("This event no longer exists.");
                    hideRightPanels();
                    renderCalendar();
                    return;
                }
                selectedEvent = ev;
                bool isMeeting = ev is Meeting;
                viewEventTitleLabel.Text = ev.title;
                label3.Text = "Type: " + (isMeeting ? "Meeting" : "Event");
                label4.Text = "Date: " + ev.date.ToString("MM/dd/yy");
                label5.Text = "Time: " + ev.getTimeText();
                richTextBox1.Text = ev.description;

                // only personal events can be edited or deleted here, and only managers delete meetings
                viewEventEditButton.Visible = !isMeeting;
                viewEventDeleteButton.Visible = !isMeeting;
                viewEventDeleteMeetingButton.Visible = isMeeting && loggedInUser.role == "MANAGER";
                showRightPanel(calendarScreenViewEventPanel);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load the event: " + ex.Message);
            }
        }

        private void viewEventCloseButton_Click(object sender, EventArgs e)
        {
            hideRightPanels();
        }

        // FR 3: View Event List
        private void button3_Click(object sender, EventArgs e)
        {
            if (calendarScreenViewEventListPanel.Visible)
            {
                hideRightPanels();
                return;
            }
            try
            {
                buildEventList();
                showRightPanel(calendarScreenViewEventListPanel);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load the event list: " + ex.Message);
            }
        }

        // makes one row (name, date, time) for every event, like the sample rows in the designer
        private void buildEventList()
        {
            flowLayoutPanel1.Controls.Clear();
            List<Event> events = loggedInUser.getEventList();
            foreach (Event ev in events)
            {
                TableLayoutPanel row = new TableLayoutPanel();
                row.ColumnCount = 3;
                row.RowCount = 1;
                row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
                row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
                row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
                row.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
                row.Size = new Size(300, 20);
                row.Tag = ev.eventID;
                row.Click += new EventHandler(eventListRow_Click);
                row.Controls.Add(makeListLabel(ev.title, ev.eventID), 0, 0);
                row.Controls.Add(makeListLabel(ev.date.ToString("MM/dd/yy"), ev.eventID), 1, 0);
                row.Controls.Add(makeListLabel(ev.getTimeText(), ev.eventID), 2, 0);
                flowLayoutPanel1.Controls.Add(row);
            }
            if (events.Count == 0)
            {
                Label empty = new Label();
                empty.AutoSize = true;
                empty.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
                empty.Text = "No events yet.";
                flowLayoutPanel1.Controls.Add(empty);
            }
        }

        private Label makeListLabel(string text, int eventID)
        {
            Label label = new Label();
            label.Dock = DockStyle.Fill;
            label.AutoEllipsis = true;
            label.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
            label.Text = text;
            label.Tag = eventID;
            label.Click += new EventHandler(eventListRow_Click);
            return label;
        }

        private void eventListRow_Click(object sender, EventArgs e)
        {
            int eventID = (int)((Control)sender).Tag;
            showEventDetails(eventID);
        }
    }
}
