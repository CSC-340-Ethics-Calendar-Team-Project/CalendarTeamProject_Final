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
        // FR 9: Select Calendar Display
        private void dayViewButton_Click(object sender, EventArgs e)
        {
            currentView = "Day";
            hideRightPanels();
            renderCalendar();
        }

        private void weekViewButton_Click(object sender, EventArgs e)
        {
            currentView = "Week";
            hideRightPanels();
            renderCalendar();
        }

        private void monthViewButton_Click(object sender, EventArgs e)
        {
            currentView = "Month";
            hideRightPanels();
            renderCalendar();
        }

        private void monthCalendar1_DateChanged(object sender, DateRangeEventArgs e)
        {
            if (loggedInUser == null)
            {
                return;
            }

            DateTime newSelectedDate = monthCalendar1.SelectionStart.Date;
            bool viewPeriodChanged;

            if (currentView == "Day")
            {
                viewPeriodChanged = newSelectedDate != selectedDate.Date;
            }
            else if (currentView == "Week")
            {
                DateTime currentWeekStart = selectedDate.Date.AddDays(-(int)selectedDate.DayOfWeek);
                DateTime newWeekStart = newSelectedDate.AddDays(-(int)newSelectedDate.DayOfWeek);
                viewPeriodChanged = newWeekStart != currentWeekStart;
            }
            else
            {
                viewPeriodChanged = newSelectedDate.Year != selectedDate.Year
                    || newSelectedDate.Month != selectedDate.Month;
            }

            selectedDate = newSelectedDate;
            if (viewPeriodChanged)
            {
                renderCalendar();
            }
        }

        // gets the events of the selected view from the database and draws them in the grid
        private void renderCalendar()
        {
            try
            {
                List<Event> events = loggedInUser.selectCalendarView(currentView, selectedDate);
                DateTime firstDay = loggedInUser.viewRangeStart;
                int columns = 7;
                int rows = 1;
                if (currentView == "Day")
                {
                    columns = 1;
                }
                if (currentView == "Month")
                {
                    if (firstDay.AddDays(-(int)firstDay.DayOfWeek) != firstDay)
                    {
                        rows = 6;
                        firstDay = firstDay.AddDays(-(int)firstDay.DayOfWeek);
                    }
                }

                // the weekday names do not fit the Day view
                calendarScreenTableLayoutPanel.Visible = (currentView != "Day");
                if (currentView == "Day")
                {
                    calendarScreenViewTitleLabel.Text = selectedDate.ToString("dddd, MMMM d, yyyy");
                }
                else if (currentView == "Week")
                {
                    calendarScreenViewTitleLabel.Text = "Week of " + loggedInUser.viewRangeStart.ToString("MMM d") + " - " + loggedInUser.viewRangeEnd.ToString("MMM d, yyyy");
                }
                else
                {
                    calendarScreenViewTitleLabel.Text = selectedDate.ToString("MMMM yyyy");
                }

                calendarScreenCalendarViewPanel.SuspendLayout();
                calendarScreenCalendarViewPanel.Controls.Clear();
                calendarScreenCalendarViewPanel.ColumnStyles.Clear();
                calendarScreenCalendarViewPanel.RowStyles.Clear();
                calendarScreenCalendarViewPanel.ColumnCount = columns;
                calendarScreenCalendarViewPanel.RowCount = rows;
                for (int c = 0; c < columns; c++)
                {
                    calendarScreenCalendarViewPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / columns));
                }
                for (int r = 0; r < rows; r++)
                {
                    calendarScreenCalendarViewPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / rows));
                }
                for (int i = 0; i < columns * rows; i++)
                {
                    calendarScreenCalendarViewPanel.Controls.Add(makeDayCell(firstDay.AddDays(i), events), i % columns, i / columns);
                }
                calendarScreenCalendarViewPanel.ResumeLayout(true);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load the calendar: " + ex.Message);
            }
        }

        // makes one day of the grid: the date on top and the events of that day below it
        private Panel makeDayCell(DateTime day, List<Event> events)
        {
            Panel cell = new Panel();
            cell.Dock = DockStyle.Fill;
            cell.Margin = new Padding(0);

            ListBox list = new ListBox();
            list.Dock = DockStyle.Fill;
            list.BorderStyle = BorderStyle.None;
            list.BackColor = Color.WhiteSmoke;
            list.IntegralHeight = false;
            list.Font = new Font("Microsoft Sans Serif", 8.25F);
            List<Event> dayEvents = new List<Event>();
            foreach (Event ev in events)
            {
                if (ev.date.Date == day.Date)
                {
                    dayEvents.Add(ev);
                    string mark = (ev is Meeting) ? "[M] " : "";
                    list.Items.Add(mark + DateTime.Today.Add(ev.startTime).ToString("h:mmtt") + " " + ev.title);
                }
            }
            list.Tag = dayEvents;
            list.SelectedIndexChanged += new EventHandler(dayList_SelectedIndexChanged);

            Label dayLabel = new Label();
            dayLabel.Dock = DockStyle.Top;
            dayLabel.Height = 20;
            dayLabel.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold);
            if (currentView == "Month")
            {
                dayLabel.Text = day.Day.ToString();
            }
            else
            {
                dayLabel.Text = day.ToString("ddd MM/dd");
            }
            if (currentView == "Month" && day.Month != selectedDate.Month)
            {
                dayLabel.ForeColor = Color.Gray;
            }
            if (day.Date == DateTime.Today)
            {
                dayLabel.BackColor = SystemColors.GradientInactiveCaption;
            }

            // the list is added first so that the label keeps the top of the cell
            cell.Controls.Add(list);
            cell.Controls.Add(dayLabel);
            return cell;
        }
    }
}
