using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delivery.Service
{
    public class DeliveryPersonService : IDeliveryPersonService
    {
        private readonly IDeliveryPersonRepository _DeliveryPersonRepository;

        public DeliveryPersonService(IDeliveryPersonRepository DeliveryPersonRepository)
        {
            _DeliveryPersonRepository = DeliveryPersonRepository;
        }

        public List<DeliveryPerson> GetDeliveryPerson()
        { 
        
            //חישובים
            //var students =  _studentRepository.GetStudents();
            //חשובים
            return _DeliveryPersonRepository.GetDeliveryPerson();
        }

        public DeliveryPerson GetById(int id)
        {
            return _DeliveryPersonRepository.GetById(id);
        }
    }
}
