using Delivery.Core.Repositories;
using DeliveryProject.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delivery.Service
{
    public class RecipientService : IRecipientService
    {
        private readonly IRecipientRepository _RecipientRepository;

        public RecipientService(IRecipientRepository RecipientRepository)
        {
            _RecipientRepository = RecipientRepository;
        }

        public List<Recipient> GetRecipient()
        {

            //חישובים
            //var students =  _studentRepository.GetStudents();
            //חשובים
            return _RecipientRepository.GetRecipient();
        }

        public Recipient GetById(int id)
        {
            return _RecipientRepository.GetById(id);
        }
    }
}
