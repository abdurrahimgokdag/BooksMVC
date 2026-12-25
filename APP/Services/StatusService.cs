using APP.Domain;
using APP.Models;
using CORE.Models;
using CORE.Services;
using Microsoft.EntityFrameworkCore;

namespace APP.Services
{
    public class StatusService : DbService<Status>, IService<StatusRequest, StatusResponse>
    {
        public StatusService(DbContext db) : base(db)
        {
        }

        protected override IQueryable<Status> DbQuery()
        {
            return base.DbQuery().Include(s => s.Users).OrderBy(s => s.Title);
        }

        public IQueryable<StatusResponse> Query()
        {
            return DbQuery().Select(s => new StatusResponse
            {
                Id = s.Id,
                Title = s.Title,
                UserCountR = s.Users.Count,
                UserNamesR = string.Join(", ", s.Users.Select(u => u.UserName))
            });
        }

        public StatusRequest Edit(int id)
        {
            var entity = DbSingle(id);
            if (entity is null)
                return null;
            return new StatusRequest
            {
                Id = entity.Id,
                Title = entity.Title
            };
        }

        public CommandResponse Add(StatusRequest request)
        {
            if (DbQuery().Any(s => s.Title == request.Title.Trim()))
                return Error("Status with the same title exists!");
            var entity = new Status
            {
                Title = request.Title.Trim()
            };
            DbAdd(entity);
            return Success(entity.Id, "Status created successfully.");
        }

        public CommandResponse Update(StatusRequest request)
        {
            if (DbQuery().Any(s => s.Id != request.Id && s.Title == request.Title.Trim()))
                return Error("Status with the same title exists!");
            var entity = DbSingle(request.Id);
            if (entity is null)
                return Error("Status not found!");
            entity.Title = request.Title.Trim();
            DbUpdate(entity);
            return Success(entity.Id, "Status updated successfully.");
        }

        public CommandResponse Remove(int id)
        {
            var entity = DbSingle(id);
            if (entity is null)
                return Error("Status not found!");
            // Bire-çok: kullanıcısı olan status silinemez (AuthorService gibi).
            if (entity.Users.Any())
                return Error("Status has relational users!");
            DbRemove(entity);
            return Success(entity.Id, "Status deleted successfully.");
        }
    }
}