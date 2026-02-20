using CRUDopreation.Areas.Identity.Data;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CRUDopreation.Data
{
    public class CRUDopreationContext : IdentityDbContext<CRUDopreationUser>
    {
        public CRUDopreationContext(DbContextOptions<CRUDopreationContext> options)
            : base(options)
        {
        }
    }
}
