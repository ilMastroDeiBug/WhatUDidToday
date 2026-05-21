using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WhatUDidToday.Domain.Timeable.Entities;
using WhatUDidToday.Domain.Timeable.Repos;

namespace WhatUDidToday.Domain.Timeable.UseCases.Queries
{
    public class GetWeekByIdQuery
    {
        private readonly IWeekRepository _repository;
        public GetWeekByIdQuery(IWeekRepository repository)
        {
            _repository = repository;
        }
        public Day Execute(Guid id)
        {
            var l = _repository.GetWeekById(id);
            return l;
        }
    }
}
