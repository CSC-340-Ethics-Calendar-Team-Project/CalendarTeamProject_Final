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
        // the user who is logged in (an Employee or a Manager), null when nobody is logged in
        private Employee loggedInUser = null;

        // the calendar view and date that are shown
        private string currentView = "Month";
        private DateTime selectedDate = DateTime.Today;

        // the event that is open in the View Event window
        private Event selectedEvent = null;

        // the user IDs that match the items of the participants list in the Add Event window
        private List<int> participantChoiceIDs = new List<int>();

        // NR 3: the last time the user moved the mouse or pressed a key
        private DateTime lastActivity = DateTime.Now;

        public calendarForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Application.AddMessageFilter(new ActivityFilter(this));
            showLoginScreen();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
