using Unova.App.Contracts.Common;

namespace Unova.App.Contracts;

public interface ICopyService : IUnovaContract<CopyReadDto, CopyDetailDto, CopyCreateDto>, IUnovaEditable<CopyReadDto, CopyUpdateDto>
{
}
