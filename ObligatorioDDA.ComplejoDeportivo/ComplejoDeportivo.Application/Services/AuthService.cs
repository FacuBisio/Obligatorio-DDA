using ComplejoDeportivo.Application.Abstracciones;
using ComplejoDeportivo.Application.Dtos;
using ComplejoDeportivo.Domain.Entities;
using ComplejoDeportivo.Domain.Enums;
using ComplejoDeportivo.Domain.Excepciones;
using ComplejoDeportivo.Domain.Repositories;

namespace ComplejoDeportivo.Application.Services
{
    public class AuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEncriptadorPassword _encriptador;
        private readonly IGeneradorTokenJwt _generadorJwt;

        public AuthService(
            IUnitOfWork unitOfWork,
            IEncriptadorPassword encriptador,
            IGeneradorTokenJwt generadorJwt)
        {
            _unitOfWork = unitOfWork;
            _encriptador = encriptador;
            _generadorJwt = generadorJwt;
        }

        public async Task<AuthRespuestaDto> Registrar(RegistrarUsuarioDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Password) || dto.Password.Length < 6)
                throw new ExcepcionDeDominio("La contraseña debe tener al menos 6 caracteres.");

            if (await _unitOfWork.UsuarioRepository.ExisteEmail(dto.Email))
                throw new ExcepcionDeDominio($"El email '{dto.Email}' ya está registrado.");

            if (dto.Rol == RolUsuario.Socio && dto.SocioId.HasValue)
            {
                var socio = await _unitOfWork.SocioRepository.ObtenerPorId(dto.SocioId.Value)
                    ?? throw new ExcepcionEntidadNoEncontrada("Socio", dto.SocioId.Value);
            }

            var hash = _encriptador.Hashear(dto.Password);
            var usuario = new Usuario(dto.Email, hash, dto.Rol, dto.SocioId);

            await _unitOfWork.UsuarioRepository.Guardar(usuario);
            await _unitOfWork.Commit();

            return new AuthRespuestaDto
            {
                Token = _generadorJwt.GenerarToken(usuario),
                Email = usuario.Email,
                Rol = usuario.Rol,
                SocioId = usuario.SocioId
            };
        }

        public async Task<AuthRespuestaDto> Login(LoginDto dto)
        {
            var usuario = await _unitOfWork.UsuarioRepository.ObtenerPorEmail(dto.Email);
            if (usuario is null || !_encriptador.Verificar(dto.Password, usuario.PasswordHash))
                throw new ExcepcionDeDominio("Credenciales inválidas.");

            return new AuthRespuestaDto
            {
                Token = _generadorJwt.GenerarToken(usuario),
                Email = usuario.Email,
                Rol = usuario.Rol,
                SocioId = usuario.SocioId
            };
        }
    }
}