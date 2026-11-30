using BooksMVC_MIST450sec01.Models;

namespace BooksMVC_MIST450sec01.Service
{
    public interface IBookRecommendationService
    {
        List<string> GetRecommendedGenres(WeatherData weather);
    }

}

