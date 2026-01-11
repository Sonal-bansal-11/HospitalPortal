using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using HospitalPortal.Models;

namespace HospitalPortal.Data
{
    public class HospitalPortalContext : DbContext
    {
        public HospitalPortalContext (DbContextOptions<HospitalPortalContext> options)
            : base(options)
        {
        }

        public DbSet<HospitalPortal.Models.Patient> Patient { get; set; } = default!;
    }
}
