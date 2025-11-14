using DoIt.Domain.Core.ToDoAgg.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoIt.Domain.Core.ToDoAgg.Data
{
    public interface IToDoRepository
    {
        bool SetNew(NewToDoDTO toDo);

        List<ToDoInfoDTO> GetFiltered(ToDoFilterDTO dto);

        void SetComplete(Guid id, Guid userId);

        void Delete(Guid id, Guid userId);

        bool AnyToDosInCategory(Guid categoryId, Guid userId);
    }
}
