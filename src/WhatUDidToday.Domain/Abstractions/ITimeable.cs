using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WhatUDidToday.Domain.Abstractions
{
    public interface ITimeable
    {
        string Name { get; set; }
        Guid Id { get; set; }
        string Resume { get; set; }
        string Input { get; set; }
        string GetResume(string input);
    }
}
