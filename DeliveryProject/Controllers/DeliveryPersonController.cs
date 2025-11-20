using Delivery.Service;
using DeliveryProject.Core.Models;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace DeliveryProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DeliveryPersonController : ControllerBase
    {

        private readonly DeliveryPersonService _deliveryPersonService;

        public DeliveryPersonController(IDeliveryPersonService deliveryPersonService)
        {
            _DeliveryPersonService = deliveryPersonService;
        }
        // GET: api/<DeliveryPersonController>
        [HttpGet]
        public ActionResult Get()
        {
            return Ok(_DeliveryPersonService.GetDeliveryPerson());
        }

        // GET api/<DeliveryPersonController>/5
        [HttpGet("{id}")]
        public ActionResult Get(int id)
        {
            var deliver = _dataContext.DeliveryPeople.Find(x => x.DeliveryPersonId == id);
            if (deliver != null)
            {
                return Ok(deliver);
            }
            return NotFound();
        }

        // POST api/<DeliveryPersonController>
        [HttpPost]
        public ActionResult Post([FromBody] DeliveryPerson value)
        {
            var deliver = _dataContext.DeliveryPeople.Find(x => x.DeliveryPersonId == value.DeliveryPersonId);
            if (deliver != null)
            {
                return Conflict();
            }
            _dataContext.DeliveryPeople.Add(value);
            return Ok(value);
        }

        // PUT api/<DeliveryPersonController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] DeliveryPerson value)
        {
            var index = _dataContext.DeliveryPeople.FindIndex(x => x.DeliveryPersonId == id);
            _dataContext.DeliveryPeople[index].Name = value.Name;
            _dataContext.DeliveryPeople[index].Phone = value.Phone;
            _dataContext.DeliveryPeople[index].WorkDays = value.WorkDays;
            _dataContext.DeliveryPeople[index].StartTime = value.StartTime;
            _dataContext.DeliveryPeople[index].EndTime = value.EndTime;
        }

        // DELETE api/<DeliveryPersonController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
            var deliver = _dataContext.DeliveryPeople.Find(x => x.DeliveryPersonId == id);
            _dataContext.DeliveryPeople.Remove(deliver);
        }

        //public static List<DeliveryPerson> DeliveryPersons = new List<DeliveryPerson> { new DeliveryPerson { DeliveryPersonId = 1, Name = "dani", Phone = "08999999" } };

        //// GET: api/<DeliveryPersonController>
        //[HttpGet]
        //public IEnumerable<DeliveryPerson> Get()
        //{
        //    return DeliveryPersons;
        //}

        //// GET api/<DeliveryPersonController>/5
        //[HttpGet("{id}")]
        //public DeliveryPerson Get(int id)
        //{
        //    return DeliveryPersons.Find(x => x.DeliveryPersonId == id);
        //}

        //// POST api/<DeliveryPersonController>
        //[HttpPost]
        //public void Post([FromBody] DeliveryPerson value)
        //{
        //    DeliveryPersons.Add(value);
        //}

        //// PUT api/<DeliveryPersonController>/5
        //[HttpPut("{id}")]
        //public void Put(int id, [FromBody] DeliveryPerson value)
        //{
        //    var index = DeliveryPersons.FindIndex(x => x.DeliveryPersonId == id);
        //    DeliveryPersons[index].Phone = value.Phone;
        //}

        //// DELETE api/<DeliveryPersonController>/5
        //[HttpDelete("{id}")]
        //public void Delete(int id)
        //{
        //    var d = DeliveryPersons.Find(x => x.DeliveryPersonId == id);
        //    DeliveryPersons.Remove(d);
        //}
    }
}
