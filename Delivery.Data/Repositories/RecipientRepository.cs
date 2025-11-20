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
    public class RecipientRepository : IRecipientRepository
    {
        private readonly DataContext _context;

        public RecipientRepository(DataContext context)
        {
            _context = context;
        }

        public List<Recipient> GetRecipient()
        {
            return _context.Recipient;
        }

        public Recipient GetById(int id)
        {
            return _context.Recipient.Find(s => s.Id == id);
        }
    }
}
