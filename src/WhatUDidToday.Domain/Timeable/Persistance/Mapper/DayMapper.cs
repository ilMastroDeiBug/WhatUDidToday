using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WhatUDidToday.Domain.Timeable.Entities;
using WhatUDidToday.Domain.Timeable.Persistance.Dto;

namespace WhatUDidToday.Domain.Timeable.Persistance.Mapper
{
    public class DayMapper
    {
        public static DayDto ToDto(Day day)
        {
            return new DayDto
            {
                Id = day.Id.ToString(),
                Name = day.Name,
                Input = day.Input,
                Resume = day.Resume,
            };
        }

        public static Day ToDomain(DayDto dto)
        {
            return new Day(
                dto.Name,
                dto.Input
                );
        }
    }
}
