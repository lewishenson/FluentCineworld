using System;
using System.Globalization;

namespace FluentCineworld.Listings
{
    public class UriGenerator : IUriGenerator
    {
        private const string DateInUriFormat = "yyyy-MM-dd";

        public string ForDatesWithListings(Cinema cinema)
        {
            ArgumentNullException.ThrowIfNull(cinema);

            var oneYearFromNow = GetOneYearFromNow();

            return $"https://www.cineworld.co.uk/uk/data-api-service/v1/quickbook/10108/dates/in-cinema/{cinema.Id}/until/{oneYearFromNow}?attr=&lang=en_GB";

            static string GetOneYearFromNow() =>
                SystemDate.UtcNow().AddYears(1).ToString(DateInUriFormat, CultureInfo.InvariantCulture);
        }

        public string ForListings(Cinema cinema, DateOnly date)
        {
            ArgumentNullException.ThrowIfNull(cinema);

            var formattedDate = date.ToString(DateInUriFormat, CultureInfo.InvariantCulture);

            return $"https://www.cineworld.co.uk/uk/data-api-service/v1/quickbook/10108/film-events/in-cinema/{cinema.Id}/at-date/{formattedDate}?attr=&lang=en_GB";
        }
    }
}
