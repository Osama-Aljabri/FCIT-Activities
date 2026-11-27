namespace FCITActivities.Models
{
    public class Activity
    {
        public int Id { get; set; }

        public string Title { get; set; } = "";

        public string Day { get; set; } = "";

        public string Time { get; set; } = "";

        public string Location { get; set; } = "";
    }
}