using Microsoft.EntityFrameworkCore;

namespace DataAccessObjects
{
    public class HotelDbContextWithOptions : HotelDbContext
    {
        public HotelDbContextWithOptions(DbContextOptions<HotelDbContextWithOptions> options) : base()
        {
            ConfigureOptions(options);
        }

        private void ConfigureOptions(DbContextOptions options)
        {
            var dbContextOptionsField = typeof(DbContext).GetField("_options", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            if (dbContextOptionsField != null)
            {
                dbContextOptionsField.SetValue(this, options);
            }
        }
    }
}