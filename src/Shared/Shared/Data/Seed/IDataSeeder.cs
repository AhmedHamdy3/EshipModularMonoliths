using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Data.Seed
{
    public interface IDataSeeder
    {
        Task SeedAllAsync();
    }
}
