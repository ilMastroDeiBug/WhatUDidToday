using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WhatUDidToday.Domain.Timeable.Repos;

namespace WhatUDidToday.Domain.Timeable.UseCases.Commands
{
    public class GetDayResumeCommand
    {
        private IDayRepository _repo;
        public GetDayResumeCommand(IDayRepository repo)
        {
            _repo = repo;
        }
        public void Execute(Guid id, string input)
        {
            var day = _repo.GetDayById(id);
            day.GetResume(input);
            _repo.UpdateDay(day);
            _repo.SaveDay(day);
        }
    }
}
