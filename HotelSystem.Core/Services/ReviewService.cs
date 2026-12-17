using HotelSystem.Core.Interfaces;
using HotelSystem.Core.Models;

namespace HotelSystem.Core.Services;

public class ReviewService
{
    private readonly IReviewRepository _reviewRepository;

    public ReviewService(IReviewRepository reviewRepository)
    {
        _reviewRepository = reviewRepository;
    }

    // metod för att lägga till en ny recension
    public int AddReview(int rating, string? comment, int reservationId)
    {
        if (rating < 1 || rating > 5)
        {
            throw new ArgumentOutOfRangeException("Rating must be between 1 and 5.");
        }

        if (reservationId <= 0)
        {
            throw new ArgumentException("Reservation ID must be a positive number.");
        }

        var review = new Review
        {
            Rating = rating,
            Comment = comment,
            CreatedAt = DateTime.Now,
            ReservationId = reservationId
        };

        return _reviewRepository.AddReview(review);
    }

    // metod för att hämta alla recensinoner
    public List<Review> GetAllReviews()
    {
        return _reviewRepository.GetAllReviews();
    }

    public decimal? GetAverageRating()
    {
        return _reviewRepository.GetAverageRating();
    }
   
}