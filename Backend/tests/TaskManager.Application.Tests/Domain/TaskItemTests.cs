using System;
using TaskManager.Domain;
using FluentAssertions;
using Xunit;
using TaskManager.Domain.Events;
using System.Linq;

namespace TaskManager.Application.Tests.Domain
{
    public class TaskItemTests
    {
        [Fact]
        public void Constructor_WithEmptyTitle_ShouldThrowArgumentException()
        {
            // Arrange
            Action action = () => new TaskItem("");

            // Act & Assert
            action.Should().Throw<ArgumentException>();
        }

        [Fact]
        public void MarkAsCompleted_WhenCalled_ShouldSetIsCompletedToTrueAndAddDomainEvent()
        {
            // Arrange
            var task = new TaskItem("Une tâche de test");

            // Act
            task.MarkAsCompleted();

            // Assert
            task.IsCompleted.Should().BeTrue();
            task.DomainEvents.Should().HaveCount(1);
            task.DomainEvents.First().Should().BeOfType<TaskCompletedEvent>();
        }
    }
}