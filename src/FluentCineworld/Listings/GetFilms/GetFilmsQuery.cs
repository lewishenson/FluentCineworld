using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;

namespace FluentCineworld.Listings.GetFilms
{
    public class GetFilmsQuery(
        IUriGenerator uriGenerator,
        HttpClient httpClient,
        IFilmNameFormatter filmNameFormatter
    ) : IGetFilmsQuery
    {
        private readonly IUriGenerator _uriGenerator =
            uriGenerator ?? throw new ArgumentNullException(nameof(uriGenerator));
        private readonly HttpClient _httpClient =
            httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        private readonly IFilmNameFormatter _filmNameFormatter =
            filmNameFormatter ?? throw new ArgumentNullException(nameof(filmNameFormatter));

        public async Task<IEnumerable<Film>> ExecuteAsync(
            Cinema cinema,
            DateOnly date,
            CancellationToken cancellationToken
        )
        {
            ArgumentNullException.ThrowIfNull(cinema);

            var response = await GetResponse(cinema, date, cancellationToken).ConfigureAwait(false);

            if (response?.Body?.Films == null)
            {
                return Enumerable.Empty<Film>();
            }

            var films = response
                .Body.Films.Select(MapWithoutShowings)
                .ToDictionary(film => film.Id, film => film);

            AssignEventsToFilms(date, films, response.Body.Events ?? Array.Empty<EventDto>());

            return films.Values;
        }

        private async Task<ResponseDto> GetResponse(
            Cinema cinema,
            DateOnly date,
            CancellationToken cancellationToken
        )
        {
            var url = _uriGenerator.ForListings(cinema, date);
            var response = await _httpClient
                .GetFromJsonAsync<ResponseDto>(url, cancellationToken: cancellationToken)
                .ConfigureAwait(false);

            return response;
        }

        private Film MapWithoutShowings(FilmDto filmDto)
        {
            return new Film
            {
                Id = filmDto.Id,
                Name = _filmNameFormatter.Format(filmDto.Name),
                Duration = filmDto.Length,
                Days = Array.Empty<Day>(),
            };
        }

        private void AssignEventsToFilms(
            DateOnly date,
            IDictionary<string, Film> films,
            IEnumerable<EventDto> eventDtos
        )
        {
            var groupedEvents = eventDtos.GroupBy(eventDto => eventDto.FilmId);

            foreach (var group in groupedEvents)
            {
                if (group.Key == null || !films.TryGetValue(group.Key, out var film))
                {
                    continue;
                }

                var day = CreateDay(date, group);
                film.Days = new List<Day> { day };

                film.Rating = GetRating(group.First());
            }
        }

        private Day CreateDay(DateOnly date, IEnumerable<EventDto> eventDtos)
        {
            return new Day { Date = date, Showings = eventDtos.Select(Map).ToList() };
        }

        private Showing Map(EventDto eventDto)
        {
            var attributeIds = eventDto.AttributeIds ?? Array.Empty<string>();
            return new Showing
            {
                Time = DateTime.ParseExact(
                    eventDto.EventDateTime, "yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture
                ),
                AttributeIds = attributeIds,
                AttributeTexts = ShowingAttributes
                    .All.Where(attribute => attributeIds.Contains(attribute.Id))
                    .Select(attribute => attribute.Text)
                    .ToList(),
            };
        }

        private string GetRating(EventDto eventDto)
        {
            var ageRestrictionAttribute = ShowingAttributes.AgeRestrictions.FirstOrDefault(
                attribute => eventDto.AttributeIds?.Contains(attribute.Id) == true
            );

            return ageRestrictionAttribute?.Text;
        }
    }
}
