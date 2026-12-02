using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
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
            dateTimePicker2.KeyDown += timePicker_KeyDown;
            dateTimePicker3.KeyDown += timePicker_KeyDown;
            editEventStartPicker.KeyDown += timePicker_KeyDown;
            editEventEndPicker.KeyDown += timePicker_KeyDown;
            showLoginScreen();
        }

        private void timePicker_KeyDown(object sender, KeyEventArgs e)
        {
            if ((e.KeyCode != Keys.Up && e.KeyCode != Keys.Down) || !(sender is DateTimePicker picker))
            {
                return;
            }

            IntPtr editHandle = GetWindow(picker.Handle, GW_CHILD);
            int selectionStart = 0;
            int selectionEnd = 0;
            SendMessage(editHandle, EM_GETSEL, ref selectionStart, ref selectionEnd);

            int minuteStart = picker.Text.IndexOf(':') + 1;
            if (minuteStart <= 0 || selectionStart != minuteStart || selectionEnd != minuteStart + 2)
            {
                return;
            }

            picker.Value = picker.Value.AddMinutes(e.KeyCode == Keys.Up ? 15 : -15);
            e.SuppressKeyPress = true;
            e.Handled = true;
        }

        private const uint GW_CHILD = 5;
        private const uint EM_GETSEL = 0x00B0;

        [DllImport("user32.dll")]
        private static extern IntPtr GetWindow(IntPtr handle, uint command);

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr handle, uint message, ref int wParam, ref int lParam);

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
