using Delivery.Core.Repositories;
using DeliveryProject.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delivery.Service
{
    public class PackageService : IPackageService
    {
        private readonly IPackageRepository _PackageRepository;

        public PackageService(IPackageRepository PackageRepository)
        {
            _PackageRepository = PackageRepository;
        }

        public List<Package> GetPackage()
        {

            //חישובים
            //var students =  _studentRepository.GetStudents();
            //חשובים
            return _PackageRepository.GetPackage();
        }

        public Package GetById(int id)
        {
            return _PackageRepository.GetById(id);
        }
    }
}
