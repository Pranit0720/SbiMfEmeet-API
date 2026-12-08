using SBIMF.eMeeting.Business.Components.Common;
using SBIMF.eMeeting.DTO.Approval;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.Transaction.Agenda;
using SBIMF.eMeeting.DTO.Transaction.MasterAgenda;
using SBIMF.eMeeting.DTO.Transaction.Meeting;
using SBIMF.eMeeting.Interface.Transaction.MasterAgenda;
using SBIMF.eMeeting.Interface.Transaction.Meeting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static SBIMF.eMeeting.DTO.Transaction.MasterAgenda.AgendaApprovalDto;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SBIMF.eMeeting.Business.Components.Transaction.MasterAgenda
{
    public class AgendaComponent
    {
        private readonly IAgendaRepository _agendarepository;
        private readonly CommonComponent _commonComponent;

        public AgendaComponent(CommonComponent commonComponent, IAgendaRepository agendarepository)
        {
            _agendarepository = agendarepository;
            _commonComponent = commonComponent;
        }

        public async Task<Tuple<bool, string, Guid?>> InsertAgendaMaster(AgendaCreateRequestDTO agenda)
        {
            //var Encresult = _commonComponent.EncryptOnlyStringFields(agenda);
            IEnumerable<string> skipFields;
            if (agenda.AgendaKey != "")
            {
                 skipFields = new Enum_EncryptFields().GetFeilds(new Enum_EncryptFields().InsertAgenda);

            }
            else
            {
                 skipFields = new Enum_EncryptFields().GetFeilds(new Enum_EncryptFields().InsertMasterAgenda);

            }


            var resultEncryption = _commonComponent.EncryptAllFieldsExcept(agenda, skipFields);


            var result = await _agendarepository.InsertAgendaAsync(resultEncryption);

            return new Tuple<bool, string, Guid?>(result.Item1, result.Item2, result.Item3);
        }


        public async Task<Tuple<bool, string, List<MasterAgendaDTO>?>> GetAllMasterAgendasAsync(MasterAgendaRequestDTO dto)
        {

            var skipFields = new Enum_EncryptFields().GetFeilds(new Enum_EncryptFields().InsertMasterAgenda);

            var result = await _agendarepository.GetAllMasterAgendasAsync(dto);

            _commonComponent.DecryptOnlyStringFields(result.Item3);

            return new Tuple<bool, string, List<MasterAgendaDTO>>(result.Item1, result.Item2, result.Item3); 

        }


        public async Task<Tuple<bool, string, AgendaDetailsDto?>> GetMasterAgendaByIdAsync(Guid agendaId)
        {


            var result = await _agendarepository.GetAgendaDetailsByIdAsync(agendaId);
            var skipFields = new Enum_EncryptFields().GetFeilds(new Enum_EncryptFields().GetInsertAgenda);

            //_commonComponent.DecryptOnlyStringFields(result.Item3);
            var data = _commonComponent.DecryptAllFieldsExcept(result.Item3, skipFields);

            return new Tuple<bool, string, AgendaDetailsDto>(result.Item1, result.Item2, result.Item3);

        }
        public async Task<Tuple<bool, string, List<ApproveAgendaDTO>?>>GetApproveAgendaDetailsByMeetingIdAndUserId(Guid meetingId, Guid userId)
        {


            var result = await _agendarepository.GetAgendaDetailsByMeetingIdAndUserId(meetingId, userId);
            var skipFields = new Enum_EncryptFields().GetFeilds(new Enum_EncryptFields().GetAllApprovedAgenda);

            //_commonComponent.DecryptOnlyStringFields(result.Item3);
            var data = _commonComponent.DecryptAllFieldsExcept(result.Item3, skipFields);

            return new Tuple<bool, string, List<ApproveAgendaDTO?>>(result.Item1, result.Item2, data);

        }


        public async Task<Tuple<bool, string>> UpdateMasterAgendaAsync(UpdateAgendaDto dto)
        {
            var skipFields = new Enum_EncryptFields().GetFeilds(new Enum_EncryptFields().updateMasterAgenda);

            var resultEncryption = _commonComponent.EncryptAllFieldsExcept(dto, skipFields);

            var result = await _agendarepository.UpdateAgendaAsync(dto);
            return new Tuple<bool, string>(result.Item1, result.Item2);
        }

        public async Task<Tuple<bool, string>> DeleteMasterAgendaAsync(DeleteMasterAgendaRequestDto request )
        {
            var result = await _agendarepository.DeleteMasterAgendaAsync(request);
            return new Tuple<bool, string>(result.Item1, result.Item2);
        }

        public async Task<Tuple<bool, string, List<AgendaTitleDto>>> GetAllAgendaTitlesAsync(AgendaRequestTitleDto dto)
        {
            var data =  await _agendarepository.GetAllAgendaTitlesByEntityAsync(dto);

            _commonComponent.DecryptOnlyStringFields(data.Item3);

            return new Tuple<bool, string, List<AgendaTitleDto>>(data.Item1, data.Item2, data.Item3);
        }


        // for Meeting agenda

        public async Task<Tuple<bool, string, List<MeetingAgendaDto>>> GetMeetingAndAgendaAsync(MeetingAgendaRequestDTO dto)
        {
            var data = await _agendarepository.GetAllMeetingAgendaByUserEntityAsync(dto);

            var skipFields = new Enum_EncryptFields().GetFeilds(new Enum_EncryptFields().GetAllMeetingAgendaFields);

             var result = _commonComponent.DecryptAllFieldsExcept(data.Item3, skipFields);

            //var result = _commonComponent.DecryptOnlyStringFields(data.Item3);
            return new Tuple<bool, string, List<MeetingAgendaDto>>(data.Item1, data.Item2, result);
        }



        // sub agenda

        public async Task<Tuple<bool, string, List<SubAgendaDto>>> GetSubAgendaAsync(Guid parentAgendaId)
        {
            var result = await _agendarepository.GetSubAgendaByParentIdAsync(parentAgendaId);
            var skipFields = new Enum_EncryptFields().GetFeilds(new Enum_EncryptFields().GetInsertAgenda);

            //_commonComponent.DecryptOnlyStringFields(result.Item3);
            var data = _commonComponent.DecryptAllFieldsExcept(result.Item3, skipFields);

            return new Tuple<bool, string, List<SubAgendaDto>>(result.Item1, result.Item2, result.Item3);

        }

        public async Task<Tuple<bool, string, List<GetAgendaDto>>> GetAgendaByMeetingIdAsync(Guid meetingId)
        {
            var result =  await _agendarepository.GetAgendaByMeetingIdAsync(meetingId);
            var skipFields = new Enum_EncryptFields().GetFeilds(new Enum_EncryptFields().GetInsertAgenda);

            //_commonComponent.DecryptOnlyStringFields(result.Item3);
            var data = _commonComponent.DecryptAllFieldsExcept(result.Item3, skipFields);

            return new Tuple<bool, string, List<GetAgendaDto>>(result.Item1, result.Item2, data); 

        }

        public async Task<Tuple<bool, string>> UpdateAgendaOrderAsync(UpdateAgendaOrderRequest request)
        {
             var result = await _agendarepository.UpdateAgendaOrderAsync(request);
            //var result = await _agendarepository.DeleteMasterAgendaAsync(request);
            return new Tuple<bool, string>(result.Item1, result.Item2);
        }



        public async Task<Tuple<bool, string, List<AgendaApprovalDto>>> GetAgendaByMeetingIdToPublishAsync(GetpublishAgendaByMettingId dto)
        {
            
            var result =  await _agendarepository.GetAgendaByMeetingIdToPublishAsync(dto.meetingId);
            var skipFields = new Enum_EncryptFields().GetFeilds(new Enum_EncryptFields().getAllAgendapublishFileds);

            //_commonComponent.DecryptOnlyStringFields(result.Item3);
            var data = _commonComponent.DecryptAllFieldsExcept(result.Item3, skipFields);

            return new Tuple<bool, string, List<AgendaApprovalDto>>(result.Item1, result.Item2, data);
        }
        public async Task<Tuple<bool, string, List<AgendaByMeetingAndCheckerResponseDto>>> GetAgendaByMeetingIdAndCheckerAsync(GetAgendaByMeetingIdAndCheckerRequestDto dto)
        {
            
            var result =  await _agendarepository.GetAgendaByMeetingIdAndCheckerAsync(dto);
            var skipFields = new Enum_EncryptFields().GetFeilds(new Enum_EncryptFields().getAllAgendapublishFileds);

            //_commonComponent.DecryptOnlyStringFields(result.Item3);
            var data = _commonComponent.DecryptAllFieldsExcept(result.Item3, skipFields);

            return new Tuple<bool, string, List<AgendaByMeetingAndCheckerResponseDto>>(result.Item1, result.Item2, data);
        }



        public async Task<Tuple<bool, string>> PublishAgendaAsync(PublishAgendasRequestDto request)
        {
            return await _agendarepository.PublishAgendaAsync(request);
        }


        public async Task<Tuple<bool, string>> UpdateAgendaCheckerAsync(UpdateAgendaCheckerRequestDto dto)
        {
            return await _agendarepository.UpdateAgendaCheckerAsync(dto);
        }
    }
}
