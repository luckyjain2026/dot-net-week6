using AssetManagementWebApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AssetManagementWebApi.DataContext
{
    public interface IAssetDbContext
    {
        DbSet<Asset> Assets { get; set; }
        DbSet<Book> Books { get; set; }
        DbSet<Hardware> Hardwares { get; set; }
        DbSet<SoftwareLicense> SoftwareLicenses { get; set; }
        DbSet<User> Users { get; set; }
        DbSet<AssetRequest> AssetRequests { get; set; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
