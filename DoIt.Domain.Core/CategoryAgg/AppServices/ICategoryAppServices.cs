using DoIt.Domain.Core._CommentAgg.Entities;
using DoIt.Domain.Core.CategoryAgg.DTOs;
using DoIt.Domain.Core.UserAgg.Entities;
using System;

namespace DoIt.Domain.Core.CategoryAgg.AppServices
{
    public interface ICategoryAppServices
    {
        Result<bool> AddNewCategory(NewCategoryDTO dto);

        List<CategoryInfoDTO> LoadCategoryList(Guid userId);

        Result<bool> Delete(Guid id, Guid userId);
    }
}
