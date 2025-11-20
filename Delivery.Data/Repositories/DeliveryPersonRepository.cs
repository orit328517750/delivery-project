using Delivery.Core.Repositories;
using DeliveryProject;
using DeliveryProject.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delivery.Data.Repositories
{
    public class DeliveryPersonRepository : IDeliveryPersonRepository
    {
        private readonly DataContext _context;

        public DeliveryPersonRepository(DataContext context)
        {
            _context = context;
        }

        public List<DeliveryPerson> GetDeliveryPerson()
        {
            return _context.DeliveryPerson;
        }

        public DeliveryPerson GetById(int id)
        {
            return _context.DeliveryPerson.Find(s => s.Id == id);
        }
    }
}
