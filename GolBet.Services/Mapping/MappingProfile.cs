using AutoMapper;
using GolBet.Entities;
using GolBet.Services.DTOs;

namespace GolBet.Services.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Flattening by convention: 
        // MatchDto.HomeTeamName  <- Match.HomeTeam.Name 
        // MatchDto.AwayTeamCrestUrl <- Match.AwayTeam.CrestUrl 
        CreateMap<Match, MatchDto>();
        CreateMap<Match, MatchDetailDto>()
            .ForMember(dto => dto.TotalBets,
               options => options.MapFrom(match => match.Bets.Count));
        CreateMap<Team, TeamDto>();
        CreateMap<TeamFormDto, Team>().ReverseMap();
        CreateMap<MatchFormDto, Match>().ReverseMap();

        // Bet -> BetDto: teams are flattened by convention (two hops, loaded by ThenInclude).
        // PotentialPayout is a calculation, not a route, so it needs ForMember.
        CreateMap<Bet, BetDto>()
            .ForMember(dto => dto.PotentialPayout,
                options => options.MapFrom(bet => bet.Amount * bet.OddsAtPlacement));
    }
}