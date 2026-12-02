using System;

namespace Calendar_TeamProject.Classes
{
    public class Event
    {
        public int eventID { get; set; }
        public string title { get; set; }
        public DateTime date { get; set; }
        public TimeSpan startTime { get; set; }
        public TimeSpan endTime { get; set; }
        public string description { get; set; }

        public Event()
        {
        }

        public Event(string title, DateTime date, TimeSpan startTime, TimeSpan endTime, string description)
        {
            updateDetails(title, date, startTime, endTime, description);
        }

        public void updateDetails(string title, DateTime date, TimeSpan startTime, TimeSpan endTime, string description)
        {
            this.title = title;
            this.date = date;
            this.startTime = startTime;
            this.endTime = endTime;
            this.description = description;
        }

        // returns "" when the details are valid, otherwise the error message to display
        public string validateEventDetails()
        {
            if (title == null || title.Trim() == "")
            {
                return "Error: required fields are not filled!";
            }
            if (endTime <= startTime)
            {
                return "Error: end time must be after the start time!";
            }
            // NR 4: times must be in 15 minute increments
            if (startTime.Minutes % 15 != 0 || endTime.Minutes % 15 != 0 || startTime.Seconds != 0 || endTime.Seconds != 0)
            {
                return "Error: times must be in 15 minute increments!";
            }
            return "";
        }

        // example: 8:00AM-9:00AM
        public string getTimeText()
        {
            return DateTime.Today.Add(startTime).ToString("h:mmtt") + "-" + DateTime.Today.Add(endTime).ToString("h:mmtt");
        }

        public string getDetails()
        {
            return title + " on " + date.ToString("MM/dd/yy") + " at " + getTimeText();
        }
    }
}
