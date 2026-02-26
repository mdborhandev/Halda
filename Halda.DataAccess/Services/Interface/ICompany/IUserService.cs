using Halda.Core.DTO;

namespace Halda.BusinessLogic.Services.Interface.ICompany
{
    public interface IUserService
    {
        Task<bool> CreateUser(UserDTO userDto, CancellationToken token);
        Task<bool> UpdateUser(UserDTO userDto);
        Task<bool> DelteUser(string id);
        Task<UserDTO> GetUser(string id);
        Task<IEnumerable<UserDTO>> GetUsersByComid(string comid);
    }
}
