using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using RestauranteManager.DTOs;
using RestauranteManager.Models;
using RestauranteManager.Repositories;

namespace RestauranteManager.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IConfiguration _configuration;

        public AuthService(IUsuarioRepository usuarioRepository, IConfiguration configuration)
        {
            _usuarioRepository = usuarioRepository;
            _configuration = configuration;
        }

        public async Task<LoginResponseDTO> LoginAsync(LoginDTO loginDTO)
        {
            var usuario = await _usuarioRepository.GetByEmailAsync(loginDTO.Email);

            if (usuario == null || !VerificarSenha(loginDTO.Senha, usuario.SenhaHash))
            {
                return new LoginResponseDTO
                {
                    Sucesso = false,
                    Mensagem = "Email ou senha inválidos"
                };
            }

            var usuarioDTO = new UsuarioDTO
            {
                Id = usuario.Id,
                Nome = usuario.Nome,
                Email = usuario.Email,
                DataCadastro = usuario.DataCadastro
            };

            var token = GerarToken(usuarioDTO);

            return new LoginResponseDTO
            {
                UsuarioId = usuario.Id,
                Nome = usuario.Nome,
                Email = usuario.Email,
                Token = token,
                Sucesso = true,
                Mensagem = "Login realizado com sucesso"
            };
        }

        public async Task<LoginResponseDTO> RegisterAsync(RegisterDTO registerDTO)
        {
            if (await EmailExisteAsync(registerDTO.Email))
            {
                return new LoginResponseDTO
                {
                    Sucesso = false,
                    Mensagem = "Email já cadastrado"
                };
            }

            var usuario = new Usuario
            {
                Nome = registerDTO.Nome,
                Email = registerDTO.Email,
                SenhaHash = CriptografarSenha(registerDTO.Senha),
                DataCadastro = DateTime.Now,
                Ativo = true
            };

            await _usuarioRepository.AddAsync(usuario);
            await _usuarioRepository.SaveChangesAsync();

            var usuarioDTO = new UsuarioDTO
            {
                Id = usuario.Id,
                Nome = usuario.Nome,
                Email = usuario.Email,
                DataCadastro = usuario.DataCadastro
            };

            var token = GerarToken(usuarioDTO);

            return new LoginResponseDTO
            {
                UsuarioId = usuario.Id,
                Nome = usuario.Nome,
                Email = usuario.Email,
                Token = token,
                Sucesso = true,
                Mensagem = "Cadastro realizado com sucesso"
            };
        }

        public async Task<bool> EmailExisteAsync(string email)
        {
            return await _usuarioRepository.EmailExisteAsync(email);
        }

        public string GerarToken(UsuarioDTO usuario)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["Jwt:Secret"] ?? "chave-super-secreta-para-desenvolvimento-123456");
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                    new Claim(ClaimTypes.Name, usuario.Nome),
                    new Claim(ClaimTypes.Email, usuario.Email)
                }),
                Expires = DateTime.UtcNow.AddHours(8),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
                Issuer = _configuration["Jwt:Issuer"],
                Audience = _configuration["Jwt:Audience"]
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        private string CriptografarSenha(string senha)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(senha);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }

        private bool VerificarSenha(string senha, string senhaHash)
        {
            return CriptografarSenha(senha) == senhaHash;
        }
    }
}