using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WhatUDidToday.Domain.Timeable.Entities;

namespace WhatUDidToday.Domain.Timeable.Repos
{
    public interface IDayRepository
    {
        Task<Day> GetDayById(Guid id);
        Task<List<Day>> GetAllDays();
        Task UpdateDay(Day day);
        Task DeleteDay(Day day);
        Task SaveDay(Day day);
    }
}
