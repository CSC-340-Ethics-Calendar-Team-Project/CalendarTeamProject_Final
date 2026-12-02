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
        // NR 3: remembers when the user last used the mouse or keyboard
        private class ActivityFilter : IMessageFilter
        {
            private calendarForm form;

            public ActivityFilter(calendarForm form)
            {
                this.form = form;
            }

            public bool PreFilterMessage(ref Message m)
            {
                // mouse move, mouse click and key press
                if (m.Msg == 0x0200 || m.Msg == 0x0201 || m.Msg == 0x0100)
                {
                    form.lastActivity = DateTime.Now;
                }
                return false;
            }
        }

        // NR 1 and NR 3: runs every second
        private void clockTimer_Tick(object sender, EventArgs e)
        {
            calendarScreenClockLabel.Text = DateTime.Now.ToString("MM/dd/yyyy h:mm:ss tt");
            if (loggedInUser != null && (DateTime.Now - lastActivity).TotalMinutes >= 5)
            {
                logOutUser();
            }
        }

        // FR 1: Log In
        private void loginScreenLoginButton_Click(object sender, EventArgs e)
        {
            try
            {
                string username = loginScreenUsernameLabel.Text.Trim();
                string password = loginScreenPasswordLabel.Text;
                Employee user = new Employee();
                if (!user.login(username, password))
                {
                    loginScreenErrorLabel.Visible = true;
                    loginScreenPasswordLabel.Text = "";
                    return;
                }
                // a manager needs the Manager class so that he or she can create and delete meetings
                if (user.role == "MANAGER")
                {
                    user = new Manager();
                    user.login(username, password);
                }
                loggedInUser = user;
                showCalendarScreen();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not reach the database: " + ex.Message);
            }
        }

        private void showLoginScreen()
        {
            loggedInUser = null;
            calendarPanel.Visible = false;
            loginPanel.Visible = true;
            loginScreenUsernameLabel.Text = "";
            loginScreenPasswordLabel.Text = "";
            loginScreenErrorLabel.Visible = false;
            this.AcceptButton = loginScreenLoginButton;
        }

        private void showCalendarScreen()
        {
            loginPanel.Visible = false;
            calendarPanel.Visible = true;
            this.AcceptButton = null;
            calendarScreenWelcomeLabel.Text = "Welcome " + loggedInUser.name + "!";
            currentView = "Month";
            selectedDate = DateTime.Today;
            monthCalendar1.SetDate(selectedDate);
            lastActivity = DateTime.Now;
            hideRightPanels();
            renderCalendar();
        }

        // FR 10: Log Out
        private void button1_Click(object sender, EventArgs e)
        {
            logOutUser();
        }

        private void logOutUser()
        {
            if (loggedInUser != null)
            {
                loggedInUser.logOut();
            }
            selectedEvent = null;
            hideRightPanels();
            calendarScreenCalendarViewPanel.Controls.Clear();
            showLoginScreen();
        }
    }
}
