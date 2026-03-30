using RestauranteManager.DTOs;
using RestauranteManager.Models;
using RestauranteManager.Repositories;

namespace RestauranteManager.Services
{
    public class EnderecoService : IEnderecoService
    {
        private readonly IEnderecoRepository _enderecoRepository;
        private readonly IUsuarioRepository _usuarioRepository;

        public EnderecoService(IEnderecoRepository enderecoRepository, IUsuarioRepository usuarioRepository)
        {
            _enderecoRepository = enderecoRepository;
            _usuarioRepository = usuarioRepository;
        }

        public async Task<EnderecoDTO> AdicionarEnderecoAsync(CreateEnderecoDTO enderecoDTO)
        {
            var usuario = await _usuarioRepository.GetByIdAsync(enderecoDTO.UsuarioId);
            if (usuario == null)
                throw new Exception("Usuário não encontrado");

            var endereco = new Endereco
            {
                UsuarioId = enderecoDTO.UsuarioId,
                Logradouro = enderecoDTO.Logradouro,
                Numero = enderecoDTO.Numero,
                Complemento = enderecoDTO.Complemento,
                Bairro = enderecoDTO.Bairro,
                Cidade = enderecoDTO.Cidade,
                Estado = enderecoDTO.Estado,
                CEP = enderecoDTO.CEP,
                Principal = enderecoDTO.Principal
            };

            // Se for o primeiro endereço ou marcado como principal, atualizar outros
            var enderecosExistentes = await _enderecoRepository.GetEnderecosByUsuarioAsync(enderecoDTO.UsuarioId);
            if (!enderecosExistentes.Any())
            {
                endereco.Principal = true;
            }
            else if (endereco.Principal)
            {
                foreach (var e in enderecosExistentes)
                {
                    e.Principal = false;
                    _enderecoRepository.Update(e);
                }
            }

            await _enderecoRepository.AddAsync(endereco);
            await _enderecoRepository.SaveChangesAsync();

            return MapToEnderecoDTO(endereco);
        }

        public async Task<IEnumerable<EnderecoDTO>> GetEnderecosByUsuarioAsync(int usuarioId)
        {
            var enderecos = await _enderecoRepository.GetEnderecosByUsuarioAsync(usuarioId);
            return enderecos.Select(e => MapToEnderecoDTO(e));
        }

        public async Task<bool> DeleteEnderecoAsync(int enderecoId, int usuarioId)
        {
            var endereco = await _enderecoRepository.GetByIdAsync(enderecoId);

            if (endereco == null || endereco.UsuarioId != usuarioId)
                throw new Exception("Endereço não encontrado");

            if (endereco.Principal)
                throw new Exception("Não é possível excluir o endereço principal");

            _enderecoRepository.Remove(endereco);
            await _enderecoRepository.SaveChangesAsync();

            return true;
        }

        public async Task<EnderecoDTO> SetEnderecoPrincipalAsync(int enderecoId, int usuarioId)
        {
            var endereco = await _enderecoRepository.GetByIdAsync(enderecoId);

            if (endereco == null || endereco.UsuarioId != usuarioId)
                throw new Exception("Endereço não encontrado");

            // Remover principal de todos os endereços do usuário
            var enderecosUsuario = await _enderecoRepository.GetEnderecosByUsuarioAsync(usuarioId);
            foreach (var e in enderecosUsuario)
            {
                e.Principal = false;
                _enderecoRepository.Update(e);
            }

            endereco.Principal = true;
            _enderecoRepository.Update(endereco);
            await _enderecoRepository.SaveChangesAsync();

            return MapToEnderecoDTO(endereco);
        }

        private EnderecoDTO MapToEnderecoDTO(Endereco endereco)
        {
            return new EnderecoDTO
            {
                Id = endereco.Id,
                UsuarioId = endereco.UsuarioId,
                Logradouro = endereco.Logradouro,
                Numero = endereco.Numero,
                Complemento = endereco.Complemento,
                Bairro = endereco.Bairro,
                Cidade = endereco.Cidade,
                Estado = endereco.Estado,
                CEP = endereco.CEP,
                Principal = endereco.Principal
            };
        }
    }
}