using AutoMapper;
using SBIMF.eMeeting.Business.Components.Common;
using SBIMF.eMeeting.DTO.Transaction.AboutUs;
using SBIMF.eMeeting.Interface.Transaction.AboutUs;

namespace SBIMF.eMeeting.Business.Components.Transaction
{
    public class AboutUsComponent
    {
        private readonly CommonComponent _commonComponent;
        private readonly IAboutUsRepository _aboutUsRepository;
        private readonly IMapper _mapper;

        public AboutUsComponent(IAboutUsRepository aboutUsRepository, CommonComponent commonComponent, IMapper mapper)
        {
            _aboutUsRepository = aboutUsRepository;
            _commonComponent = commonComponent;
            _mapper = mapper;
        }

        public async Task<Tuple<bool, string, AboutUsDTO?>> GetByEntityId(Guid entityId)
        {
            var aboutResult = await _aboutUsRepository.GetByEntityIdAsync(entityId);

            if (aboutResult.AboutUs != null)
            {
                _commonComponent.DecryptOnlyStringFields(aboutResult.AboutUs);
            }

            return Tuple.Create(aboutResult.IsSuccess, aboutResult.Message, aboutResult.AboutUs);
        }

        public async Task<Tuple<bool, string>> Insert(CreateAboutUsDto about)
        {
            if (string.IsNullOrEmpty(about.Text) && string.IsNullOrEmpty(about.Image))
            {
                return new Tuple<bool, string>(false, "At least Text or Image is required.");
            }

            //var skipFields = new Enum_EncryptFields().GetFeilds(new Enum_EncryptFields().AboutUs);
            _commonComponent.EncryptOnlyStringFields(about);

            var result = await _aboutUsRepository.InsertAsync(about);
            return new Tuple<bool, string>(result.IsSuccess, result.Message);
        }

        public async Task<Tuple<bool, string>> Update(UpdateAboutUsDto about)
        {
            if (about.AboutUsId <= 0)
            {
                return new Tuple<bool, string>(false, "Invalid Id.");
            }

            //var skipFields = new Enum_EncryptFields().GetFeilds(new Enum_EncryptFields().AboutUs);
            _commonComponent.EncryptOnlyStringFields(about);

            var result = await _aboutUsRepository.UpdateAsync(about);
            return new Tuple<bool, string>(result.IsSuccess, result.Message);
        }

        public async Task<Tuple<bool, string>> Delete(int id)
        {
            if (id <= 0)
            {
                return new Tuple<bool, string>(false, "Invalid Id.");
            }

            var result = await _aboutUsRepository.DeleteAsync(id);
            return new Tuple<bool, string>(result.IsSuccess, result.Message);
        }

    }
}
