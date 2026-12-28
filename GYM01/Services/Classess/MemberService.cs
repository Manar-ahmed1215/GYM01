using AutoMapper;
using GYM01.Entities;
using GYM01.Repositories.Interfaces;
using GYM01.Services.Interfaces;
using GYM01.ViewModels.Members;

namespace GYM01.Services.Classess
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepositorie _memberRepository;
        private readonly IMapper _mapper;

        public MemberService(IMemberRepositorie memberRepository , IMapper mapper)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
        }
        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<Member>, IEnumerable<MemberViewModel>>(members);
        }
    }
}
