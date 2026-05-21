using WhatUDidToday.Domain.Abstractions;

namespace WhatUDidToday.Domain.Timeable.Entities
{
    public class Day:ITimeable
    {
        public string Input { get; set; }
        public string Name { get; set; }
        public string Resume { get; set; }
        public Guid Id { get; set; }

        public Day(string input, string name) 
        {
            Input = input;
            Name = name;
            Resume = GetResume(input);
            Id = Guid.NewGuid();

        }
        public string GetResume(string input)
        {
            if (Resume == null)
            {
                throw new InvalidOperationException("name must be something");
            }
            else
            {
               return Resume = input;
            }
        }
    }
}
