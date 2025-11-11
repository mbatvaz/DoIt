using DoIt.Domain.Core._CommentAgg.Entities;
using DoIt.Domain.Core.ToDoAgg.DTOs;

namespace DoIt.Domain.Core.TaskAgg.Entities
{
    public class ToDo : BaseEntity
    {
        public string Title { get; private set; }
        public string? Description { get; private set; }
        public bool IsCompleted { get; private set; }
        public Guid CategoryId { get; private set; }
        public Guid UserId { get; private set; }
        public DateTime DueDate { get; private set; }
        public DateTime? CompletedAt { get; private set; }

        private ToDo() { }

        public static Result<ToDo> Create(NewToDoDTO newToDo)
        {
            if(newToDo.Title.Length > 50)
                return Result<ToDo>.Failure("عنوان کار باید کمتر از 50 کاراکتر باشد");
            if(string.IsNullOrWhiteSpace(newToDo.Title))
                return Result<ToDo>.Failure("باید مقداری برای عنوان وارد شود");
            if(newToDo.Description.Length > 150)
                return Result<ToDo>.Failure("توضیحات کار باید کمتر از 150 کاراکتر باشد");
            if (newToDo.DueDate < DateTime.UtcNow)
                return Result<ToDo>.Failure("تاریخ پایان نمی‌تواند قبل از امروز باشد");


            return Result<ToDo>.Success(
                "کار با موفقیت ایجاد شد",
                new ToDo
                {
                    Title = newToDo.Title,
                    Description = newToDo.Description,
                    CategoryId = newToDo.CategoryId,
                    DueDate = newToDo.DueDate,
                    UserId = newToDo.UserId,
                    IsCompleted = false
                });
        }

        public Result<bool> MarkAsCompleted()
        {
            if (IsCompleted)
                return Result<bool>.Failure("کار قبلا تکمیل شده است");
            IsCompleted = true;
            CompletedAt = DateTime.Now;
            return Result<bool>.Success("کار با موفقیت تکمیل شد");
        }
    }
}
