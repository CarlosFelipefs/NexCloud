using AutoMapper;
using NexCloud.Dominio.Dto;
using NexCloud.Dominio.Entidades;
using NexCloud.Dominio.Payments;
using NexCloud.Dominio.Support;
using System.Net.Sockets;
using System.Numerics;

namespace NexCloud.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // ==========================================
            // 👤 USER
            // ==========================================
            CreateMap<User, UserDto>()
                .ReverseMap();

            // ==========================================
            // 📦 PLAN
            // ==========================================
            CreateMap<Plan, PlanDto>()
                .ReverseMap();

            // ==========================================
            // 🛠 SERVICE
            // ==========================================
            CreateMap<Service, ServiceDto>()
                .ForMember(dest => dest.UserName,
                    opt => opt.MapFrom(src => src.User != null ? src.User.Name : null))
                .ReverseMap()
                .ForMember(dest => dest.User, opt => opt.Ignore());

            // ==========================================
            // 🌐 HOSTING ACCOUNT
            // ==========================================
            CreateMap<HostingAccount, HostingAccountDto>()
                .ForMember(dest => dest.UserName,
                    opt => opt.MapFrom(src => src.Users != null ? src.Users.Name : null))
                .ForMember(dest => dest.PlanName,
                    opt => opt.MapFrom(src => src.Plans != null ? src.Plans.Name : null))
                .ForMember(dest => dest.ServerNodeIP,
                    opt => opt.MapFrom(src => src.ServerNode != null ? src.ServerNode.IPAddress : null))
                .ReverseMap()
                .ForMember(dest => dest.Users, opt => opt.Ignore())
                .ForMember(dest => dest.Plans, opt => opt.Ignore())
                .ForMember(dest => dest.ServerNode, opt => opt.Ignore());

            // ==========================================
            // 🎮 GAME SERVER
            // ==========================================
            CreateMap<GameServer, GameServerDto>()
                .ForMember(dest => dest.UserName,
                    opt => opt.MapFrom(src => src.Users != null ? src.Users.Name : null))
                .ForMember(dest => dest.ServerNodeIP,
                    opt => opt.MapFrom(src => src.ServerNode != null ? src.ServerNode.IPAddress : null))
                .ReverseMap()
                .ForMember(dest => dest.Users, opt => opt.Ignore())
                .ForMember(dest => dest.ServerNode, opt => opt.Ignore());

            // ==========================================
            // 💳 PAYMENT
            // ==========================================
            CreateMap<Payment, PaymentDto>()
                .ForMember(dest => dest.UserName,
                    opt => opt.MapFrom(src => src.User != null ? src.User.Name : null))
                .ReverseMap()
                .ForMember(dest => dest.User, opt => opt.Ignore());

            // ==========================================
            // 🎫 TICKET
            // ==========================================
            CreateMap<Ticket, TicketDto>()
                .ForMember(dest => dest.UserName,
                    opt => opt.MapFrom(src => src.User != null ? src.User.Name : null))
                .ReverseMap()
                .ForMember(dest => dest.User, opt => opt.Ignore());

            // ==========================================
            // 💬 TICKET MESSAGE
            // ==========================================
            CreateMap<TicketMessage, TicketMessageDto>()
                .ReverseMap()
                .ForMember(dest => dest.Ticket, opt => opt.Ignore());

            // ==========================================
            // 🖥 SERVER NODE
            // ==========================================
            CreateMap<ServerNode, ServerNodeDto>()
                .ReverseMap();
        }
    }
}
