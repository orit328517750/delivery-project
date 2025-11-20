using Delivery.Core.Repositories;
using DeliveryProject.Core.Models;
using DeliveryProject;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delivery.Data.Repositories
{
    public class PackageRepository : IPackageRepository 
    { 
        private readonly DataContext _context;

        public PackageRepository(DataContext context)
        {
            _context = context;
        }

        public List<Package> GetPackage()
        {
            return _context.Package;
        }

        public Package GetById(int id)
        {
            return _context.Package.Find(s => s.Id == id);
        }
    }
}
