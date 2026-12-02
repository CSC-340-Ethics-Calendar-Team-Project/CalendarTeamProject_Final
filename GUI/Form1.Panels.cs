using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calendar_TeamProject
{
    public partial class calendarForm : Form
    {
        // shows one of the windows on the right side of the calendar and hides the others
        private void showRightPanel(Panel panel)
        {
            hideRightPanels();
            panel.Visible = true;
            panel.BringToFront();
        }

        private void hideRightPanels()
        {
            calendarScreenViewEventPanel.Visible = false;
            calendarScreenViewEventListPanel.Visible = false;
            calendarScreenAddEventPanel.Visible = false;
            calendarScreenEditEventPanel.Visible = false;
        }
    }
}
