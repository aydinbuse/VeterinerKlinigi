using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace VeterinerKlinigi.Data;

public class ClinicContextFactory : IDesignTimeDbContextFactory<ClinicContext>
{
    public ClinicContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<ClinicContext>().UseSqlite("Data Source=clinic.db").Options;
        return new ClinicContext(options);
    }
}
