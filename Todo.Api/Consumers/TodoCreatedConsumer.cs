using MassTransit;
using Microsoft.EntityFrameworkCore;
using TodoMessages;

namespace TodoApi.Consumers;

public class TodoCreatedConsumer(TodoDbContext dbContext, ILogger<TodoCreatedConsumer> logger)
    : IConsumer<TodoCreated>
{
    public async Task Consume(ConsumeContext<TodoCreated> context)
    {
        using var _ = logger.BeginScope("{TodoSyntheticId}", context.Message.SyntheticId);
        var todo = await dbContext.Todos.SingleAsync(
            t => t.SyntheticId == context.Message.SyntheticId,
            cancellationToken: context.CancellationToken
        );

        logger.LogInformation("Todo {Id} has been created with title {Title}", todo.Id, todo.Title);
    }
}
