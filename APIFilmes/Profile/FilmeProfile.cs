using APIFilmes.Infra.Data.Dtos;
using APIFilmes.Models;

namespace APIFilmes.Profile
{
    public class FilmeProfile : Profile
    {
        public FilmeProfile()
        {
            CreateMap<CreateFilmeDto, Filme>();
            CreateMap<UpdateFilmeDto, Filme>();
            CreateMap<Filmes, UpdateFilmeDto>();
            CreateMap<Filmes, ReadFilmeDto>();
        }
    }
}
