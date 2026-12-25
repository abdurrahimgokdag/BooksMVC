using APP.Domain;
using APP.Models;
using CORE.Models;
using CORE.Services;
using Microsoft.EntityFrameworkCore;

namespace APP.Services
{
    public class UserService : DbService<User>, IService<UserRequest, UserResponse>
    {
        public UserService(DbContext db) : base(db)
        {
        }

        protected override IQueryable<User> DbQuery()
        {
            return base.DbQuery().Include(u => u.Status)
                .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
                .OrderByDescending(u => u.Score)
                .ThenByDescending(u => u.RegistrationDate)
                .ThenBy(u => u.UserName);
        }

        public IQueryable<UserResponse> Query()
        {
            return DbQuery().Select(u => new UserResponse
            {
                Id = u.Id,
                UserName = u.UserName,
                Password = u.Password,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Gender = u.Gender,
                BirthDate = u.BirthDate,
                RegistrationDate = u.RegistrationDate,
                Score = u.Score,
                IsOnline = u.IsOnline,
                StatusId = u.StatusId,

                PasswordR = new string('*', u.Password.Length),
                FullNameR = u.FirstName + " " + u.LastName,
                GenderR = u.Gender.ToString(),
                BirthDateR = u.BirthDate.HasValue ? u.BirthDate.Value.ToString("MM/dd/yyyy")
                    : string.Empty,
                RegistrationDateR = u.RegistrationDate.ToString("MM/dd/yyyy HH:mm:ss"),
                ScoreR = u.Score.ToString("N1"),
                IsOnlineR = u.IsOnline ? "Yes" : "No",
                StatusTitleR = u.Status.Title,
                RoleNamesR = string.Join("<br>", u.UserRoles.Select(ur => ur.Role.Name))
            });
        }

        public UserRequest Edit(int id)
        {
            var entity = DbSingle(id);
            if (entity is null)
                return null;
            return new UserRequest
            {
                Id = entity.Id,
                UserName = entity.UserName,
                Password = entity.Password,
                FirstName = entity.FirstName,
                LastName = entity.LastName,
                Gender = entity.Gender,
                BirthDate = entity.BirthDate,
                Score = entity.Score,
                StatusId = entity.StatusId,
                RoleIds = entity.RoleIds
            };
        }

        public CommandResponse Add(UserRequest request)
        {
            if (DbQuery().Any(u => u.UserName == request.UserName.Trim()))
                return Error("User with the same user name exists!");
            var entity = new User
            {
                UserName = request.UserName.Trim(),
                Password = request.Password.Trim(),
                FirstName = request.FirstName?.Trim(),
                LastName = request.LastName?.Trim(),
                Gender = request.Gender,
                BirthDate = request.BirthDate,
                RegistrationDate = DateTime.Now, // formdan gelmez, burada atanır
                Score = request.Score ?? 0,
                StatusId = request.StatusId ?? 0,
                RoleIds = request.RoleIds
            };
            DbAdd(entity);
            return Success(entity.Id, "User created successfully.");
        }

        public CommandResponse Update(UserRequest request)
        {
            if (DbQuery().Any(u => u.Id != request.Id && u.UserName == request.UserName.Trim()))
                return Error("User with the same user name exists!");
            var entity = DbSingle(request.Id);
            if (entity is null)
                return Error("User not found!");

            // Delete the relational UserRole entities first.
            if (request.RoleIds is not null)
                DbRemove(entity.UserRoles);

            entity.UserName = request.UserName.Trim();
            entity.Password = request.Password.Trim();
            entity.FirstName = request.FirstName?.Trim();
            entity.LastName = request.LastName?.Trim();
            entity.Gender = request.Gender;
            entity.BirthDate = request.BirthDate;
            if (request.Score.HasValue)
                entity.Score = request.Score.Value;
            if (request.StatusId.HasValue)
                entity.StatusId = request.StatusId.Value;
            if (request.RoleIds is not null)
                entity.RoleIds = request.RoleIds;
            DbUpdate(entity);
            return Success(entity.Id, "User updated successfully.");
        }

        public CommandResponse Remove(int id)
        {
            var entity = DbSingle(id);
            if (entity is null)
                return Error("User not found!");
            DbRemove(entity.UserRoles);
            DbRemove(entity);
            return Success(entity.Id, "User deleted successfully.");
        }
    }
}