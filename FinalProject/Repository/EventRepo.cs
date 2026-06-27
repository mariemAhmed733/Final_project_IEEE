using FinalProject.Interfaces;
using FinalProject.Model;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
namespace FinalProject.Repository
{
    public class EventRepo:ImplememtationRepo<Event>,IEventRepo
    {

        private readonly SystemContext context;
        public EventRepo(SystemContext context) : base(context)
        {
            this.context = context;
        }
        public Event GetByIdWithSession(Guid eventId)
        {
            var result=context.Events.Include(e=>e.sessions).FirstOrDefault( e=>e.E_Id==eventId);
            return result;
        }
    }
}
