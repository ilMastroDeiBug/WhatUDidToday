using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WhatUDidToday.Domain.Abstractions;

namespace WhatUDidToday.Domain.Timeable.Entities
{
    public class Week:ITimeable
    {
        public string Input { get; set; }
        public string Resume { get; set; }
        public string Name { get; set; }
        public Guid Id { get; set; }
        public List<Day> Days { get; set; }
        public Week(string input, string name)
        {
            Input = input;
            Resume = GetResume(input);
            Name = name;
            Id = Guid.NewGuid();
            Days = new List<Day>();
        }
        public string GetResume(string input)
        {
            return Input;
        }
        public void AddDay(Day day)
        {
            Days.Add(day);
        }
    }
}
