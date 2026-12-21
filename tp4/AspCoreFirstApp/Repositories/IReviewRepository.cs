using Microsoft.Extensions.Options;
using MongoDB.Driver;
using AspCoreFirstApp.Models;
namespace AspCoreFirstApp.Repositories;

public interface IReviewRepository
{
    Task<List<Review>> GetByMovieAsync(int movieId);
    Task AddAsync(Review review);
    Task<double> GetAverageRatingAsync(int movieId);
}

public class ReviewRepository : IReviewRepository
{
    private readonly IMongoCollection<Review> _reviews;
    public ReviewRepository(IOptions<MongoDbSettings> o)
    {
        var client = new MongoClient(o.Value.ConnectionString);
        _reviews = client.GetDatabase(o.Value.DatabaseName).GetCollection<Review>("reviews");
    }
    public Task<List<Review>> GetByMovieAsync(int movieId) => _reviews.Find(r => r.MovieId == movieId).ToListAsync();
    public Task AddAsync(Review review) => _reviews.InsertOneAsync(review);
    public async Task<double> GetAverageRatingAsync(int movieId)
    {
        var res = await _reviews.Aggregate().Match(r => r.MovieId == movieId)
            .Group(r => r.MovieId, g => new { Avg = g.Average(x => x.Rating) }).FirstOrDefaultAsync();
        return res?.Avg ?? 0;
    }
}