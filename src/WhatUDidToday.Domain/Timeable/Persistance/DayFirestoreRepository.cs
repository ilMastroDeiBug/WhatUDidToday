using Google.Cloud.Firestore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WhatUDidToday.Domain.Timeable.Entities;
using WhatUDidToday.Domain.Timeable.Persistance.Dto;
using WhatUDidToday.Domain.Timeable.Persistance.Mapper;
using WhatUDidToday.Domain.Timeable.Repos;

namespace WhatUDidToday.Domain.Timeable.Persistance
{
    public class DayFirestoreRepository : IDayRepository
    {
        string path = AppDomain.CurrentDomain.BaseDirectory + @"cloudfire.json";
        FirestoreDb db;

        public DayFirestoreRepository()
        {
            Environment.SetEnvironmentVariable("GOOGLE_APPLICATION_CREDENTIALS", path);
            db = FirestoreDb.Create("whatudidtoday-13b55");
        }
        public async Task SaveDay(Day day)
        {
            CollectionReference collection = db.Collection("user_days");


            DocumentReference document = collection.Document(day.Id.ToString());

            await document.SetAsync(DayMapper.ToDto(day));
        }
        public async Task DeleteDay(Day day)
        {
            List<Day> days = new List<Day>();
            CollectionReference collection = db.Collection("user_days");
            DocumentReference document = collection.Document(day.Id.ToString());
            await document.DeleteAsync();
        }
        public async Task<Day> GetDayById(Guid id)
        {
            DocumentReference document = db.Collection("user_days").Document(id.ToString());
            DocumentSnapshot snapshot = await document.GetSnapshotAsync();
            if (snapshot.Exists)
            {
                DayDto dto = snapshot.ConvertTo<DayDto>();
                return DayMapper.ToDomain(dto);
            }
            else throw new ArgumentException("Id inhexistent", nameof(id));

        }
        public async Task<List<Day>> GetAllDays()
        {
            List<Day> days = new List<Day>();
            CollectionReference collection = db.Collection("user_days");
            QuerySnapshot querySnapshot = await collection.GetSnapshotAsync();
            foreach (var snapshot in querySnapshot)
            {
                if (snapshot.Exists)
                {
                    DayDto dto = snapshot.ConvertTo<DayDto>();
                    var day = DayMapper.ToDomain(dto);
                    days.Add(day);
                }
            }
            return days;
        }
    }
}
