using DeliveryProject.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delivery.Core.Repositories
{
    public class IDeliveryPersonRepository
    {
        public List<DeliveryPerson> GetDeliveryPerson();

        public DeliveryPerson GetById(int id);
    }
}
