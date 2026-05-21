using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WhatUDidToday.Domain.Timeable.Entities;

namespace WhatUDidToday.Domain.Timeable.Repos
{
    public interface IWeekRepository
    {
        Day GetWeekById(Guid id);
        List<Day> GetAllDays();
        void UpdateWeek(Guid id);
        void DeleteWeek(Guid id);
        void SaveWeek(Guid id);
    }
}
