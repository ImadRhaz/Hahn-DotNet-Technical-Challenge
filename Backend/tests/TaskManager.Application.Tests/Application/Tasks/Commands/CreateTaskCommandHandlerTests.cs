using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;
using FluentAssertions;
using TaskManager.Application.Interfaces;
using TaskManager.Application.Tasks.Commands.CreateTask;
using TaskManager.Domain;

namespace TaskManager.Application.Tests.Application.Tasks.Commands
{
    public class CreateTaskCommandHandlerTests
    {
        private readonly Mock<IAppDbContext> _mockContext;
        private readonly Mock<DbSet<TaskItem>> _mockDbSet;
        private readonly CreateTaskCommandHandler _handler;

        public CreateTaskCommandHandlerTests()
        {
            _mockDbSet = new Mock<DbSet<TaskItem>>();
            _mockContext = new Mock<IAppDbContext>();
            _mockContext.Setup(c => c.Tasks).Returns(_mockDbSet.Object);
            _handler = new CreateTaskCommandHandler(_mockContext.Object);
        }

        [Fact]
        public async Task Handle_GivenValidCommand_ShouldAddTaskAndSaveChanges()
        {
            
            var command = new CreateTaskCommand("Faire les courses");

            
            var result = await _handler.Handle(command, CancellationToken.None);

            
            result.Should().NotBe(Guid.Empty);
            _mockDbSet.Verify(db => db.Add(It.IsAny<TaskItem>()), Times.Once);
            _mockContext.Verify(c => c.SaveChangesAsync(CancellationToken.None), Times.Once);
        }
    }
}