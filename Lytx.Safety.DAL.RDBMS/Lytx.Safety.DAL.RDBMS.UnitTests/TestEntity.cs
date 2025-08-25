using Lytx.Safety.DAL.RDBMS.Interfaces;
using System;

namespace Lytx.Safety.DAL.RDBMS.UnitTests
{
 

    namespace Lytx.Safety.DAL.RDBMS.UnitTests
    {

        public class TestEntity : IEntity
        {
            public int Id { get; set; }
            public string? CreatedBy { get; set; }
            public string? ModifiedBy { get; set; }
            public DateTime CreatedDate { get; set; }
            public DateTime? ModifiedDate { get; set; }
            public bool IsDeleted { get; set; }
        }

    }

}
