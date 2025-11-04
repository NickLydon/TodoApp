using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using TodoApi.TodoLists;
using TodoEntities;

namespace TodoApi;

internal static class TodoListApi
{
    public static RouteGroupBuilder MapTodoLists(this IEndpointRouteBuilder routes)
    {
        var group = routes.MapGroup("/todo-lists");

        group.WithTags("Todo Lists");

        // Add security requirements, all incoming requests to this API *must*
        // be authenticated with a valid user.
        group.RequireAuthorization(pb => pb.RequireCurrentUser());

        // Rate limit all of the APIs
        group.RequirePerUserRateLimit();

        // Validate the parameters
        group.WithParameterValidation(typeof(CreateTodoListRequest));

        group.MapPost(
            "/",
            async Task<Created<TodoListResponse>> (
                TodoDbContext db,
                CreateTodoListRequest todoListRequest,
                CurrentUser owner
            ) =>
            {
                // Check if a todo list with the same title already exists for this user
                var existingTodoList = await db
                    .TodoLists.AsNoTracking()
                    .Include(tl => tl.Items)
                    .FirstOrDefaultAsync(tl =>
                        tl.Title == todoListRequest.Title && tl.OwnerId == owner.Id
                    );
                if (existingTodoList != null)
                {
                    return TypedResults.Created(
                        $"/todo-lists/{existingTodoList.Id}",
                        existingTodoList.ToResponse()
                    );
                }

                var todoList = new TodoList
                {
                    Id = Guid.NewGuid(),
                    Title = todoListRequest.Title,
                    OwnerId = owner.Id,
                };
                db.TodoLists.Add(todoList);
                await db.SaveChangesAsync();

                return TypedResults.Created($"/todo-lists/{todoList.Id}", todoList.ToResponse());
            }
        );

        group.MapGet(
            "/{id:guid}",
            async Task<Results<Ok<TodoListResponse>, NotFound>> (
                Guid id,
                TodoDbContext db,
                CurrentUser owner
            ) =>
            {
                var existingTodoList = await db
                    .TodoLists.AsNoTracking()
                    .Include(tl => tl.Items)
                    .FirstOrDefaultAsync(tl => tl.Id == id && tl.OwnerId == owner.Id);
                return existingTodoList != null
                    ? TypedResults.Ok(existingTodoList.ToResponse())
                    : TypedResults.NotFound();
            }
        );

        return group;
    }
}
