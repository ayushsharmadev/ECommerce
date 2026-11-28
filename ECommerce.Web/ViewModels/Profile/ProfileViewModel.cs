namespace ECommerce.Web.ViewModels.Profile
{
    public class ProfileViewModel
    {
        public string FirstName { get; set; }
            = string.Empty;

        public string LastName { get; set; }
            = string.Empty;

        public string Email { get; set; }
            = string.Empty;

        public string PhoneNumber { get; set; }
            = string.Empty;

        public string? AlternatePhoneNumber { get; set; }

        public string? ProfileImageUrl { get; set; }

        public string? AddressLine1 { get; set; }

        public string? AddressLine2 { get; set; }

        public string? City { get; set; }

        public string? State { get; set; }

        public string? Country { get; set; }

        public string? PostalCode { get; set; }

        public DateTime MemberSince { get; set; }


        public IFormFile? ProfileImage { get; set; }

        public int CompletionPercentage
        {
            get
            {
                var totalFields = 10;

                var completed = 0;

                if (!string.IsNullOrWhiteSpace(FirstName))
                    completed++;

                if (!string.IsNullOrWhiteSpace(LastName))
                    completed++;

                if (!string.IsNullOrWhiteSpace(PhoneNumber))
                    completed++;

                if (!string.IsNullOrWhiteSpace(
                    AlternatePhoneNumber))
                    completed++;

                if (!string.IsNullOrWhiteSpace(
                    AddressLine1))
                    completed++;

                if (!string.IsNullOrWhiteSpace(
                    City))
                    completed++;

                if (!string.IsNullOrWhiteSpace(
                    State))
                    completed++;

                if (!string.IsNullOrWhiteSpace(
                    Country))
                    completed++;

                if (!string.IsNullOrWhiteSpace(
                    PostalCode))
                    completed++;

                if (!string.IsNullOrWhiteSpace(
                    ProfileImageUrl))
                    completed++;

                return
                    (int)Math.Round(
                        (double)completed
                        / totalFields * 100);
            }
        }
    }
}