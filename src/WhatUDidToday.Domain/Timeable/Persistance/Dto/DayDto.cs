
using Google.Cloud.Firestore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WhatUDidToday.Domain.Timeable.Persistance.Dto
{
    [FirestoreData]public class DayDto
    {
        [FirestoreProperty]public string Id { get; set; }
        [FirestoreProperty] public string Name { get; set; }
        [FirestoreProperty] public string Input { get; set; }
        [FirestoreProperty] public string Resume { get; set; }

        public DayDto()
        {
            
        }
    }
}
