using Microsoft.Extensions.Options;
using MongoDB.Driver;
using AspCoreFirstApp.Models;

namespace AspCoreFirstApp.Services;

public class ReviewService
{
    private readonly IMongoCollection<Review> _reviews;

    public ReviewService(IOptions<MongoDbSettings> options)
    {
        var client = new MongoClient(options.Value.ConnectionString);
        _reviews = client.GetDatabase(options.Value.DatabaseName)
                         .GetCollection<Review>("reviews");
    }

    public Task<List<Review>> GetByMovieAsync(int movieId)
        => _reviews.Find(r => r.MovieId == movieId).ToListAsync();

    public Task CreateAsync(Review review) => _reviews.InsertOneAsync(review);

    public async Task<double> GetAverageRatingAsync(int movieId)
    {
    var result = await _reviews.Aggregate()
        .Match(r => r.MovieId == movieId)
        .Group(r => r.MovieId, g => new { Avg = g.Average(x => x.Rating) })
        .FirstOrDefaultAsync();
    return result?.Avg ?? 0;
    }
}