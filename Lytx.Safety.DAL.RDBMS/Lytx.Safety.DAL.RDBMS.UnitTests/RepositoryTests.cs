using Lytx.Safety.DAL.RDBMS.Implementations;
using Lytx.Safety.DAL.RDBMS.Interfaces;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using System;

namespace Lytx.Safety.DAL.RDBMS.UnitTests
{
    namespace Lytx.Safety.DAL.RDBMS.UnitTests
    {
        [TestFixture]
        public class RepositoryTests
        {
            private Mock<DbContext> _mockContext;
            private Mock<DbSet<TestEntity>> _mockDbSet;
            private Repository<TestEntity> _repository;

            [SetUp]
            public void SetUp()
            {
                _mockContext = new Mock<DbContext>();
                _mockDbSet = new Mock<DbSet<TestEntity>>();
                _mockContext.Setup(m => m.Set<TestEntity>()).Returns(_mockDbSet.Object);
                _repository = new Repository<TestEntity>(_mockContext.Object);
            }

            [Test]
            public async Task GetByIdAsync_ShouldReturnEntity_WhenEntityExists()
            {
                var entity = new TestEntity { Id = 1 };
                _mockDbSet.Setup(m => m.FindAsync(new object[] { 1 }, It.IsAny<CancellationToken>()))
                          .ReturnsAsync(entity);

                var result = await _repository.GetByIdAsync(1, CancellationToken.None);

                Assert.AreEqual(entity, result);
            }

            [Test]
            public async Task GetByIdAsync_ShouldReturnNull_WhenEntityDoesNotExist()
            {
                _mockDbSet.Setup(m => m.FindAsync(new object[] { 1 }, It.IsAny<CancellationToken>()))
                          .ReturnsAsync((TestEntity?)null);

                var result = await _repository.GetByIdAsync(1, CancellationToken.None);

                Assert.IsNull(result);
            }

    

            [Test]
            public async Task AddAsync_ShouldAddEntity()
            {
                var entity = new TestEntity { Id = 1 };
                _mockDbSet.Setup(m => m.AddAsync(entity, It.IsAny<CancellationToken>()))
                          .ReturnsAsync((EntityEntry<TestEntity>?)null);

                var result = await _repository.AddAsync(entity, CancellationToken.None);

                _mockDbSet.Verify(m => m.AddAsync(entity, It.IsAny<CancellationToken>()), Times.Once);
                _mockContext.Verify(m => m.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
                Assert.AreEqual(entity, result);
            }

            [Test]
            public async Task AddRangeAsync_ShouldAddEntities()
            {
                var entities = new List<TestEntity> { new TestEntity { Id = 1 }, new TestEntity { Id = 2 } };
                _mockDbSet.Setup(m => m.AddRangeAsync(entities, It.IsAny<CancellationToken>()))
                          .Returns(Task.CompletedTask);

                var result = await _repository.AddRangeAsync(entities, CancellationToken.None);

                _mockDbSet.Verify(m => m.AddRangeAsync(entities, It.IsAny<CancellationToken>()), Times.Once);
                _mockContext.Verify(m => m.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
                Assert.AreEqual(entities, result);
            }

           
            [Test]
            public async Task UpdateRangeAsync_ShouldUpdateEntities()
            {
                var entities = new List<TestEntity> { new TestEntity { Id = 1 }, new TestEntity { Id = 2 } };

                await _repository.UpdateRangeAsync(entities, CancellationToken.None);

                _mockDbSet.Verify(m => m.UpdateRange(entities), Times.Once);
                _mockContext.Verify(m => m.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
            }

            [Test]
            public async Task DeleteAsync_ShouldDeleteEntity()
            {
                var entity = new TestEntity { Id = 1 };

                await _repository.DeleteAsync(entity, CancellationToken.None);

                _mockDbSet.Verify(m => m.Remove(entity), Times.Once);
                _mockContext.Verify(m => m.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
            }

          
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
}


