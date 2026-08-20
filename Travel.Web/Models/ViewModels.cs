using Travel.Web.DTOs.CommentDtos;
using Travel.Web.DTOs.DestinationDtos;
using Travel.Web.DTOs.QuestionDtos;
using Travel.Web.DTOs.ReservationDtos;
using Travel.Web.DTOs.TourDtos;
using Travel.Web.Services.ReservationServices;

namespace Travel.Web.Models
{
    public class DashboardViewModel
    {
        public long TotalTours { get; set; }
        public long ActiveTours { get; set; }
        public long PassiveTours { get; set; }
        public long TotalReservations { get; set; }
        public long MonthlyReservations { get; set; }
        public long TotalUsers { get; set; }
        public long NewUsersThisMonth { get; set; }
        public long PendingQuestions { get; set; }
        public double OverallRating { get; set; }
        public List<MonthlyReservationDto> MonthlyChart { get; set; } = new();
        public string? MostReservedTour { get; set; }
        public int MostReservedCount { get; set; }
        public string? HighestRevenueTour { get; set; }
        public decimal HighestRevenue { get; set; }
        public List<TourCardDto> PopularTours { get; set; } = new();
        public List<ResultReservationDto> RecentReservations { get; set; } = new();
        public List<ResultCommentDto> RecentComments { get; set; } = new();
        public List<ResultQuestionDto> PendingQuestionList { get; set; } = new();
    }

    public class HomeViewModel
    {
        public List<TourCardDto> PopularTours { get; set; } = new();
        public List<ResultDestinationDto> Destinations { get; set; } = new();
        public List<ResultCommentDto> RecentComments { get; set; } = new();
    }

    public class ToursListViewModel
    {
        public List<TourCardDto> Tours { get; set; } = new();
        public List<ResultCategoryDtoLite> Categories { get; set; } = new();
        public List<string> Countries { get; set; } = new();
        public TourFilterDto Filter { get; set; } = new();
    }

    public class ResultCategoryDtoLite
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int Count { get; set; }
    }

    public class TourDetailViewModel
    {
        public ResultTourDto Tour { get; set; } = new();
        public RatingSummaryDto Rating { get; set; } = new();
        public List<ResultCommentDto> Comments { get; set; } = new();
        public List<ResultQuestionDto> Questions { get; set; } = new();
        public List<TourCardDto> Similar { get; set; } = new();
        public bool IsFavorite { get; set; }
    }

    public class ProfileViewModel
    {
        public DTOs.UserDtos.ResultUserDto User { get; set; } = new();
        public List<ResultReservationDto> Reservations { get; set; } = new();
        public List<TourCardDto> Favorites { get; set; } = new();
        public List<ResultCommentDto> Comments { get; set; } = new();
        public List<ResultQuestionDto> Questions { get; set; } = new();
    }
}
