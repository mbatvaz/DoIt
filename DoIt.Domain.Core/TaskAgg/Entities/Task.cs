using DoIt.Domain.Core._CommentAgg.Entities;
using DoIt.Domain.Core.CategoryAgg.Entities;
using DoIt.Domain.Core.TaskAgg.DTOs;
using DoIt.Domain.Core.UserAgg.Entities;

namespace DoIt.Domain.Core.TaskAgg.Entities
{
    public class Task : BaseEntity
    {
        public string Title { get; private set; }
        public string Description { get; private set; }
        public bool IsCompleted { get; private set; }
        public Guid CategoryId { get; private set; }
        public Guid UserId { get; private set; }
        public DateTime DueDate { get; private set; }
        public DateTime? CompletedAt { get; private set; }

        private Task() { }

        public static Result<Task> Create(NewTaskDTO newTask)
        {
            if(newTask.Title.Length > 50)
                return Result<Task>.Failure("عنوان کار باید کمتر از 50 کاراکتر باشد");
            if(newTask.Description.Length > 150)
                return Result<Task>.Failure("توضیحات کار باید کمتر از 150 کاراکتر باشد");
            if (newTask.DueDate < DateTime.UtcNow)
                return Result<Task>.Failure("تاریخ پایان نمی‌تواند قبل از امروز باشد");


            return Result<Task>.Success(
                "کار با موفقیت ایجاد شد",
                new Task
                {
                    Title = newTask.Title,
                    Description = newTask.Description,
                    CategoryId = newTask.CategoryId,
                    DueDate = newTask.DueDate,
                    UserId = newTask.UserId,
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
