using DevBBQ.Application.InputModels;
using DevBBQ.Application.ViewModels;
using System.Collections.Generic;

namespace DevBBQ.Application.Services.Interfaces
{
    public interface IBBQParticipantsService
    {
        BBQParticipantsViewModel GetById(int id, int participantId);
        int? Create(int id, NewBBQParticipantsInputModel inputModel);
        public bool Delete(int id, int participantId);
        List<BBQParticipantsViewModel> GetAll(int id);
    }
}