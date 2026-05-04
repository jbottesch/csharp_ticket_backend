using AutoMapper;
using TicketApi.DTOs;
using TicketApi.Models;

public class TicketProfile : Profile
{
    public TicketProfile()
    {
        CreateMap<TicketUpdateDto, Ticket>()
            .ForAllMembers(opt =>
            {
                var sourceProp = typeof(TicketUpdateDto)
                    .GetProperty(opt.DestinationMember.Name);

                opt.PreCondition((TicketUpdateDto src) =>
                    sourceProp?.GetValue(src) != null);
            });

        CreateMap<Ticket, TicketReadDto>();
    }
}