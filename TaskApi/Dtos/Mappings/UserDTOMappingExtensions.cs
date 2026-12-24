using TaskApi.Models;

namespace TaskApi.Dtos.Mappings
{
    public static class UserDTOMappingExtensions
    {
        public static IEnumerable<User> ToReponseList(this IEnumerable<User> users) 
        {
            if (users == null || !users.Any()) return Enumerable.Empty<User>();

            return users.Select(u => new User
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email,
            });
        }
    }
}
