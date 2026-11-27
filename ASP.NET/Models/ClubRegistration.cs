namespace FCITActivities.Models
{
    // Saves a club registration request, not a password or an authenticated account.
    public class ClubRegistration
    {
        public int Id { get; set; }

        public string Email { get; set; } = "";

        public string Club { get; set; } = "";
    }
}
