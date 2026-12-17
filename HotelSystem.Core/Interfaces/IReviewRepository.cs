using HotelSystem.Core.Models;

namespace HotelSystem.Core.Interfaces;

public interface IReviewRepository
{
    int AddReview(Review review);
    
    List<Review> GetAllReviews();
    decimal? GetAverageRating();
}