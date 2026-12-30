namespace FluentCineworld.Sites
{
    public class UriGenerator : IUriGenerator
    {
        private const string DateInUriFormat = "yyyy-MM-dd";

        public string ForCinemaSites()
        {
            var oneYearFromNow = GetOneYearFromNow();

            return $"https://www.cineworld.co.uk/uk/data-api-service/v1/quickbook/10108/cinemas/with-event/until/{oneYearFromNow}?attr=&lang=en_GB";

            static string GetOneYearFromNow() =>
                SystemDate.UtcNow().AddYears(1).ToString(DateInUriFormat, System.Globalization.CultureInfo.InvariantCulture);
        }
    }
}
