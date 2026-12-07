using School.Domain.Contracts;
using School.Domain.Enums;
using School.Services.Abstraction;

namespace School.Services.Services
{
    public class OurTeamService : PostService, IOurTeamService
    {
        public OurTeamService(IUnitOfWork unitOfWork)
            : base(unitOfWork)
        {
        }

        protected override PostType ContentType =>
            PostType.OurTeam;

        protected override MediaCategory MediaCategory =>
            MediaCategory.OurTeam;
    }
}
