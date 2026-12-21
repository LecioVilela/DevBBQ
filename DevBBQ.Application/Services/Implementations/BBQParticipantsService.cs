using DevBBQ.Application.InputModels;
using DevBBQ.Application.Services.Interfaces;
using System.Linq;
using System.Collections.Generic;
using DevBBQ.Application.ViewModels;
using DevBBQ.Core.Entities;
using DevBBQ.Infrastructure.Persistence;

namespace DevBBQ.Application.Services.Implementations
{
    public class BBQParticipantsService : IBBQParticipantsService
    {
        private readonly DevBBQDbContext _dbContext;

        public BBQParticipantsService(DevBBQDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public int? Create(int id, NewBBQParticipantsInputModel inputModel)
        {
            if (!_dbContext.BBQs.Any(bbq => bbq.Id == id))
            {
                return null;
            }

            var bbqParticipants = new BBQParticipant(inputModel.Name, inputModel.Contribution)
            {
                BBQId = id
            };

            _dbContext.BBQParticipants.Add(bbqParticipants);
            _dbContext.SaveChanges();

            return bbqParticipants.Id;
        }

        public List<BBQParticipantsViewModel> GetAll(int id)
        {
            var participants = _dbContext.BBQParticipants.Where(b => b.BBQId == id);

            var bbqViewModel = participants
            .Select(b => new BBQParticipantsViewModel(b.Id, b.Name, b.Contribution, b.BBQId))
            .ToList();

            return bbqViewModel;
        }

        public BBQParticipantsViewModel GetById(int id, int participantId)
        {
            var bbqParticipants = _dbContext.BBQParticipants.SingleOrDefault(b => b.BBQId == id && b.Id == participantId);

            if (bbqParticipants is null)
            {
                return null;
            }

            var bbqParticipantsViewModel = new BBQParticipantsViewModel(bbqParticipants.Id, bbqParticipants.Name, bbqParticipants.Contribution, bbqParticipants.BBQId);

            return bbqParticipantsViewModel;
        }

        public bool Delete(int id, int participantId)
        {
            var participant = _dbContext.BBQParticipants.SingleOrDefault(
            p => p.BBQId == id && p.Id == participantId);

            if (participant is null)
            {
                return false;
            }

            _dbContext.BBQParticipants.Remove(participant);
            _dbContext.SaveChanges();
            return true;
        }
    }
}