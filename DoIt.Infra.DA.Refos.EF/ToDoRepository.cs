using DoIt.Domain.Core.CategoryAgg.Entities;
using DoIt.Domain.Core.TaskAgg.Entities;
using DoIt.Domain.Core.ToDoAgg.Data;
using DoIt.Domain.Core.ToDoAgg.DTOs;
using DoIt.Domain.Core.UserAgg.Entities;
using DoIt.Infra.DB.SqlServer.EF;
using Microsoft.EntityFrameworkCore;
namespace DoIt.Infra.DA.Refos.EF
{
    public class ToDoRepository(AppDbContext _db) : IToDoRepository
    {
        public bool SetNew(NewToDoDTO toDo)
        {
            _db.ToDos.Add(new ToDo()
            {
                Title = toDo.Title,
                Description = toDo.Description,
                CategoryId = toDo.CategoryId,
                UserId = toDo.UserId,
                DueDate = toDo.DueDate
            });
            return _db.SaveChanges() > 0;
        }

        public List<ToDoInfoDTO> GetFiltered(ToDoFilterDTO dto)
        {
            var query = _db.ToDos
                .AsNoTracking()
                .Where(t => t.UserId == dto.UserId)
                .AsQueryable();

            if(dto.CategoryId != Guid.Empty)
                query = query.Where(t => t.CategoryId == dto.CategoryId);

            if (dto.SearchInput is not null)
                query = query.Where(t => 
                t.Title.Contains(dto.SearchInput) && 
                t.Description.Contains(dto.SearchInput));

            switch (dto.FilterStatus)
            {
                case "Completed":
                    query = query.Where(t => t.IsCompleted == true);
                    break;
                case "Pending":
                    query = query.Where(t => t.IsCompleted == false && t.DueDate > DateTime.Now);
                    break;
                case "Overdue":
                    query = query.Where(t => t.IsCompleted == false && t.DueDate < DateTime.Now);
                    break;
                default:
                    break;
            }

            switch (dto.sortBy)
            {
                case "title":
                    query = query.OrderBy(t => t.Title);
                    break;
                case "deadline":
                    query = query.OrderBy(t => t.DueDate);
                    break;
                default : 
                    break;
            }

            return query.Select(t => new ToDoInfoDTO()
            {
                Title = t.Title,
                Description = t.Description,
                CategoryTitle = t.Category.Title,
                DueDate = t.DueDate,
                Id = t.Id,
                IsCompleted = t.IsCompleted
            }).ToList();
        }

        public void SetComplete(Guid id, Guid userId)
        {
            _db.ToDos.Where(t => t.Id == id && t.UserId == userId)
                .ExecuteUpdate(t => t
                .SetProperty(t => t.IsCompleted, true)
                .SetProperty(t => t.CompletedAt, DateTime.Now));
        }

        public void Delete(Guid id, Guid userId)
        {
            _db.ToDos.Where(t => t.Id == id && t.UserId == userId)
                .ExecuteDelete();
        }

        public bool AnyToDosInCategory(Guid categoryId, Guid userId)
        {
            return _db.ToDos.Any(t => t.CategoryId == categoryId && t.UserId == userId);
        }
    }
}
